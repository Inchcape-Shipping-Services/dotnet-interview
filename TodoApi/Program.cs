using Microsoft.AspNetCore.ResponseCompression;
using TodoApi.Middleware;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// If running in non-development, attempt to load secrets from Azure Key Vault.
// Keep local secrets (appsettings.json) for Development only.
if (!builder.Environment.IsDevelopment())
{
    // Key Vault endpoint can be provided via configuration or environment variable KEYVAULT_ENDPOINT
    var kvEndpoint = builder.Configuration["KeyVault:Endpoint"] ?? Environment.GetEnvironmentVariable("KEYVAULT_ENDPOINT");
    if (!string.IsNullOrEmpty(kvEndpoint))
    {
        try
        {
            // Use DefaultAzureCredential - works with managed identity, VS credentials, or environment variables
            var credential = new Azure.Identity.DefaultAzureCredential();
            builder.Configuration.AddAzureKeyVault(new Uri(kvEndpoint), credential);
        }
        catch (Exception ex)
        {
            // If Key Vault configuration fails, log and continue using existing configuration
            Console.WriteLine($"Warning: could not configure Azure Key Vault: {ex.Message}");
        }
    }
}

// Configure logging
builder.Logging.AddConsole();

// Add services to the container.
builder.Services.AddControllers();
// Performance: response compression and response caching
builder.Services.AddResponseCompression();
builder.Services.AddResponseCaching();

// Register DbContext
var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=todos.db";
builder.Services.AddDbContext<TodoDbContext>(options => options.UseSqlite(connectionString));

// Configure cache settings and distributed cache (Redis)
builder.Services.Configure<TodoApi.Models.CacheSettings>(builder.Configuration.GetSection("CacheSettings"));
var redisConn = builder.Configuration.GetValue<string>("Redis:ConnectionString", "localhost:6379");
builder.Services.AddStackExchangeRedisCache(options => options.Configuration = redisConn);

// JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection.GetValue<string>("Key") ?? "CHANGE_THIS_TO_A_LONG_RANDOM_SECRET";
var jwtIssuer = jwtSection.GetValue<string>("Issuer") ?? "TodoApi";
var jwtAudience = jwtSection.GetValue<string>("Audience") ?? "TodoApiUsers";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Register application services
builder.Services.AddScoped<TodoApi.Services.ITodoService, TodoApi.Services.TodoService>();
builder.Services.AddSingleton<TodoApi.Services.ICacheKeyProvider, TodoApi.Services.CacheKeyProvider>();
builder.Services.AddSingleton<TodoApi.Services.IStampService, TodoApi.Services.StampService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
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
    options.OperationFilter<TodoApi.Swagger.LoginRequestExampleOperationFilter>();
});

var app = builder.Build();

// Global exception handling middleware - should be registered early in the pipeline
app.UseGlobalExceptionHandling();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Inject custom JS that can auto-authorize the UI after login
        options.InjectJavascript("/swagger-ui/custom.js");
    });
}

app.UseHttpsRedirection();

app.UseResponseCompression();
app.UseResponseCaching();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// database initialization handled by EF Core EnsureCreated above
