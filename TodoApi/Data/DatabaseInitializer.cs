using Microsoft.Data.Sqlite;
using TodoApi.Constants;

namespace TodoApi.Data;

public class DatabaseInitializer(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString(ConfigurationKeys.DefaultConnection)
            ?? throw new InvalidOperationException($"Connection string '{ConfigurationKeys.DefaultConnection}' not found in configuration");

    public async Task InitializeAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Todos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT,
                IsCompleted INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL
            )";

        await command.ExecuteNonQueryAsync();
    }
}