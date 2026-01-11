using FluentValidation;
using TodoApi.Data;
using TodoApi.Mappers;
using TodoApi.Repositories;
using TodoApi.Services;
using TodoApi.Validators;

namespace TodoApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTodoApi(this IServiceCollection services)
    {
        services.AddDataLayer();
        services.AddRepositoryLayer();
        services.AddMapperLayer();
        services.AddServiceLayer();
        services.AddValidationLayer();
        services.AddSwaggerLayer();

        return services;
    }

    private static IServiceCollection AddDataLayer(this IServiceCollection services)
    {
        services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
        return services;
    }

    private static IServiceCollection AddRepositoryLayer(this IServiceCollection services)
    {
        services.AddScoped<ITodoRepository, TodoRepository>();
        return services;
    }

    private static IServiceCollection AddMapperLayer(this IServiceCollection services)
    {
        services.AddScoped<ITodoMapper, TodoMapper>();
        return services;
    }

    private static IServiceCollection AddServiceLayer(this IServiceCollection services)
    {
        services.AddScoped<ITodoService, TodoService>();
        return services;
    }

    private static IServiceCollection AddValidationLayer(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateTodoRequestValidator>();
        services.AddScoped<IValidationService, ValidationService>();
        return services;
    }

    private static IServiceCollection AddSwaggerLayer(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}