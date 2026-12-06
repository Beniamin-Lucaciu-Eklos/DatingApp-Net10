using System;
using Api.Abstractions;
using Api.Data;
using Api.Data.Repositories;
using Api.Services;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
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
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddAutoMapper(cfg => {}, typeof(ApplicationServiceExtensions).Assembly);

        return services;
    }

}
