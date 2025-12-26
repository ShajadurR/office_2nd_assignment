using FluentValidation;
using Mapster;
using MediatR;
using MongoDB.Driver;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Mappings;
using ProductManagementAPI.Application.Validations;
using ProductManagementAPI.Core.Entities;
using ProductManagementAPI.Core.Interfaces;
using ProductManagementAPI.Infrastructure.Authentication;
using ProductManagementAPI.Infrastructure.Caching;
using ProductManagementAPI.Infrastructure.Persistence;
using StackExchange.Redis;

namespace ProductManagementAPI.API.Config;

public static class ServiceConfiguration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // MongoDB
        var mongoSettings = configuration.GetSection("MongoDB");
        var mongoConnectionString = mongoSettings["ConnectionString"] ?? throw new ArgumentNullException("MongoDB:ConnectionString");
        var mongoDatabaseName = mongoSettings["DatabaseName"] ?? "ProductManagementDB";

        var mongoClient = new MongoClient(mongoConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseName);
        services.AddSingleton(mongoDatabase);

        // Register repositories
        services.AddScoped<IRepository<Product>>(provider =>
            new MongoDbRepository<Product>(provider.GetRequiredService<IMongoDatabase>(), "Products"));
        services.AddScoped<IRepository<Category>>(provider =>
            new MongoDbRepository<Category>(provider.GetRequiredService<IMongoDatabase>(), "Categories"));
        services.AddScoped<IRepository<User>>(provider =>
            new MongoDbRepository<User>(provider.GetRequiredService<IMongoDatabase>(), "Users"));

        // Redis Cache (resilient, non-blocking startup)
        var redisSettings = configuration.GetSection("Redis");
        var redisConnectionString = redisSettings["ConnectionString"] ?? "localhost:6379";

        // Ensure abortConnect=false so the multiplexer keeps retrying instead of throwing on startup
        if (!redisConnectionString.Contains("abortConnect", StringComparison.OrdinalIgnoreCase))
        {
            redisConnectionString = string.IsNullOrWhiteSpace(redisConnectionString)
                ? "localhost:6379,abortConnect=false"
                : (redisConnectionString.EndsWith(",") ? redisConnectionString + "abortConnect=false" : redisConnectionString + ",abortConnect=false");
        }

        // Lazy connection so startup doesn't fail if Redis is temporarily unavailable
        var lazyMux = new Lazy<IConnectionMultiplexer>(() =>
        {
            try
            {
                return ConnectionMultiplexer.Connect(redisConnectionString);
            }
            catch
            {
                // Defer failures to first actual use; callers should handle null checks if needed
                return null!;
            }
        }, isThreadSafe: true);

        services.AddSingleton<IConnectionMultiplexer>(sp => lazyMux.Value);
        services.AddScoped<ICacheService, RedisCacheService>();

        // JWT Authentication
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(MappingProfile).Assembly));

        // Mapster
        var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
        typeAdapterConfig.Scan(typeof(MappingProfile).Assembly);
        services.AddSingleton(typeAdapterConfig);

        // Validation
        services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
        services.AddValidatorsFromAssemblyContaining<LoginValidator>();

        return services;
    }

    public static IServiceCollection AddApiVersioningConfig(this IServiceCollection services)
    {
        services.AddApiVersioning(config =>
        {
            config.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
            config.AssumeDefaultVersionWhenUnspecified = true;
            config.ApiVersionReader = new Microsoft.AspNetCore.Mvc.Versioning.UrlSegmentApiVersionReader();
        });

        services.AddVersionedApiExplorer(setup =>
        {
            setup.GroupNameFormat = "'v'VVV";
            setup.SubstituteApiVersionInUrl = true;
        });

        return services;
    }

    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Product Management API",
                Version = "v1",
                Description = "RESTful API for managing products and categories with Redis caching and MongoDB storage",
                Contact = new Microsoft.OpenApi.Models.OpenApiContact
                {
                    Name = "Support"
                }
            });

            c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme."
            });

            c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { }
                }
            });

            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }

    public static IServiceCollection AddRateLimiting(this IServiceCollection services)
    {
        services.AddMemoryCache();
        return services;
    }

   
}
