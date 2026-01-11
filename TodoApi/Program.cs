using TodoApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddTodoApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API v1");
        c.RoutePrefix = "swagger";
    });
}

await app.InitializeTodoApiDatabaseAsync();

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseTodoApiMiddleware();
app.MapControllers();

await app.RunAsync();