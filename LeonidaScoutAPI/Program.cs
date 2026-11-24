using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using LeonidaScoutAPI.Auth;
using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.DTOs;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Repositories;
using LeonidaScoutAPI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

namespace LeonidaScoutAPI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("LeonidaScout")
                               ?? "Data Source=LeonidaScout.db";

        // Add services to the container.

        builder.Services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict)
            .ConfigureApiBehaviorOptions(options =>
            {
                // 400 validation errors in my error format, one detail per bad field
                options.InvalidModelStateResponseFactory = context =>
                {
                    var error = ErrorDto.Create(StatusCodes.Status400BadRequest, "Some fields are not valid.");

                    foreach (var entry in context.ModelState)
                    {
                        if (entry.Value == null)
                        {
                            continue;
                        }

                        foreach (var modelError in entry.Value.Errors)
                        {
                            error.Details.Add(new ErrorDetailDto
                            {
                                Field = JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                                Issue = modelError.ErrorMessage
                            });
                        }
                    }

                    return new BadRequestObjectResult(error);
                };
            });

        // numbers only as numbers (fixes "integer | string" in Scalar)
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        builder.Services.AddSqlite<LeonidaScoutContext>(connectionString);
        builder.Services.AddScoped<IRegionRepository, RegionRepository>();
        builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        // JWT auth + API keys
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
            })
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationHandler.SchemeName, null);

        builder.Services.AddAuthorization(options =>
        {
            // map data works with a logged in player OR an API key
            options.AddPolicy("MapAccess", policy =>
            {
                policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationHandler.SchemeName);
                policy.RequireAuthenticatedUser();
            });
        });

        // rate limit: 100 requests a minute per API key (or per IP if there's no key)
        var permitLimit = builder.Configuration.GetValue("RateLimit:PermitLimit", 100);
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("api", context =>
            {
                var apiKey = context.Request.Headers[ApiKeyAuthenticationHandler.HeaderName].ToString();
                var partitionKey = string.IsNullOrEmpty(apiKey)
                    ? context.Connection.RemoteIpAddress?.ToString() ?? "unknown"
                    : apiKey;

                return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = permitLimit,
                    Window = TimeSpan.FromMinutes(1)
                });
            });
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // migrate + seed the db on startup
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            services.GetRequiredService<LeonidaScoutContext>().Database.Migrate();
            SeedData.Initialize(services);
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.Title = "Leonida Scout API";
                options.Theme = ScalarTheme.Purple;
                options.Layout = ScalarLayout.Modern;
                options.HideClientButton = true;
            });
        }
        else
        {
            // 500s without the stack trace
            app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(ErrorDto.Create(500, "Something went wrong on the server."));
            }));
        }

        // errors with no body (401, 403, unknown urls, 429...) also get the error format
        app.UseStatusCodePages(async statusCodeContext =>
        {
            var response = statusCodeContext.HttpContext.Response;
            var message = response.StatusCode switch
            {
                401 => "You need to log in or send an API key.",
                403 => "You don't have permission to do this.",
                404 => "Nothing was found at this URL.",
                429 => "Too many requests, try again in a minute.",
                _ => ReasonPhrases.GetReasonPhrase(response.StatusCode)
            };

            await response.WriteAsJsonAsync(ErrorDto.Create(response.StatusCode, message));
        });

        app.UseHttpsRedirection();

        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        // rate limit the API but not the docs
        app.MapControllers().RequireRateLimiting("api");

        app.Run();
    }
}
