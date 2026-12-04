using System;
using Api.Abstractions;
using Api.Data;
using Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration config)
    {
        services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi();

        services.AddDbContext<ApiDbContext>(options =>
        {
            options.UseSqlite(config.GetConnectionString("DefaultConnection"));
            if (config.GetSection("Environment").GetSection("IsDevelopment").Get<bool>())

            {
                options.EnableDetailedErrors();
                options.EnableSensitiveDataLogging();
            }
        });

        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", policy =>
            {
                policy.AllowAnyHeader()
                    .AllowAnyMethod()
                    .WithOrigins("https://localhost:4200",
                         "http://localhost:4200");
            });
        });

        services.AddScoped<ITokenService, TokenService>();

        return services;
    }

}
