using TodoApi.Data;
using TodoApi.Middleware;

namespace TodoApi.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseTodoApiMiddleware(this WebApplication app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        return app;
    }

    public static async Task<WebApplication> InitializeTodoApiDatabaseAsync(this WebApplication app)
    {
        var databaseInitializer = new DatabaseInitializer(app.Configuration);
        await databaseInitializer.InitializeAsync();
        return app;
    }
}