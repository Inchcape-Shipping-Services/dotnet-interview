using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("TodoDb")
    ?? "Data Source=todos.db";
builder.Services.AddScoped<ITodoService>(_ => new TodoService(connectionString));

var app = builder.Build();

var todoService = app.Services.GetRequiredService<ITodoService>();
todoService.InitializeDatabase();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
