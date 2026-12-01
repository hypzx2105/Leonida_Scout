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
                // validation errors use my error format with one detail for each bad field
                options.InvalidModelStateResponseFactory = context =>
                {
                    var error = ErrorDto.Create(StatusCodes.Status400BadRequest, "Some fields are not valid.");

                    foreach (var entry in context.ModelState)
                    {
                        if (entry.Value == null)
                        {
                            continue;
                        }

                        // a bad json body also says the whole dto is missing, that one is not useful
                        if (entry.Key == "dto" && context.ModelState.Keys.Any(key => key.StartsWith("$")))
                        {
                            continue;
                        }

                        foreach (var modelError in entry.Value.Errors)
                        {
                            var field = entry.Key;
                            var issue = modelError.ErrorMessage;

                            // values that can't be read from the json get a simple message instead of the long .NET one
                            if (field.StartsWith("$"))
                            {
                                field = field.TrimStart('$', '.');
                                issue = "This value is not valid.";

                                if (field == "")
                                {
                                    field = "body";
                                }
                            }

                            error.Details.Add(new ErrorDetailDto
                            {
                                Field = JsonNamingPolicy.CamelCase.ConvertName(field),
                                Issue = issue
                            });
                        }
                    }

                    return new BadRequestObjectResult(error);
                };
            });

        // numbers have to be sent as numbers, not as text
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

        builder.Services.AddSqlite<LeonidaScoutContext>(connectionString);
        builder.Services.AddScoped<IRegionRepository, RegionRepository>();
        builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
        builder.Services.AddScoped<IDiscoveryRepository, DiscoveryRepository>();
        builder.Services.AddScoped<IRatingRepository, RatingRepository>();
        builder.Services.AddScoped<IProgressRepository, ProgressRepository>();

        // photos go to blob storage on Azure and to wwwroot/uploads on my laptop
        if (string.IsNullOrEmpty(builder.Configuration["Storage:ConnectionString"]))
        {
            builder.Services.AddScoped<IPhotoStorage, LocalPhotoStorage>();
        }
        else
        {
            builder.Services.AddScoped<IPhotoStorage, BlobPhotoStorage>();
        }

        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        // JWT and API key auth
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
            // map data works with a token or an API key
            options.AddPolicy("MapAccess", policy =>
            {
                policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationHandler.SchemeName);
                policy.RequireAuthenticatedUser();
            });
        });

        // max 100 requests a minute for each API key, or for each IP if there is no key
        // https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit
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

        // apply the migrations and seed the database on startup
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            services.GetRequiredService<LeonidaScoutContext>().Database.Migrate();
            SeedData.Initialize(services);
        }

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            // hide the stack trace on server errors
            app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(ErrorDto.Create(500, "Something went wrong on the server."));
            }));
        }

        // docs are on in Azure too so they can be checked online
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options.Title = "Leonida Scout API";
            options.Theme = ScalarTheme.Purple;
            options.Layout = ScalarLayout.Modern;
            options.HideClientButton = true;
        });

        // errors that come without a body like 401 or 429 also get my error format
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

        // serves the uploaded photos
        app.UseStaticFiles();

        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        // rate limit the API but not the docs
        app.MapControllers().RequireRateLimiting("api");

        app.Run();
    }
}
