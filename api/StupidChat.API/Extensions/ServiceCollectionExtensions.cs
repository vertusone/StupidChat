using StupidChat.DAL.Interfaces;
using StupidChat.DAL.Repositories;
using StupidChat.Services.Services;
using StupidChat.Services.Interfaces;

namespace StupidChat.API.Extensions;

/// <summary>
/// Extension методы для конфигурации DI контейнера
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрация всех application services
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IChatRepository, MemoryChatRepository>();
        
        services.AddScoped<IChatService, ChatService>();
        
        return services;
    }
    
    /// <summary>
    /// Конфигурация CORS политик
    /// </summary>
    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                // ИСПРАВЛЕНО: Можно расширить список origins через конфигурацию
                policy.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });
        
        return services;
    }
    
    /// <summary>
    /// Конфигурация Swagger/OpenAPI
    /// </summary>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerDocument(config =>
        {
            config.Title = "StupidChat.API API";
            config.Version = "v1";
            config.Description = "A simple chat API";
        });
        
        return services;
    }
}

