using LeonidaScoutAPI.Data;
using LeonidaScoutAPI.Repositories;
using Microsoft.EntityFrameworkCore;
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

        builder.Services.AddControllers();
        builder.Services.AddSqlite<LeonidaScoutContext>(connectionString);
        builder.Services.AddScoped<IRegionRepository, RegionRepository>();
        builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // apply the migrations and seed the database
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

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
