using Microsoft.Data.Sqlite;
using TodoApi.Constants;

namespace TodoApi.Data;

public class DbConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString(ConfigurationKeys.DefaultConnection)
            ?? throw new InvalidOperationException($"Connection string '{ConfigurationKeys.DefaultConnection}' not found in configuration");

    public async Task<SqliteConnection> CreateConnectionAsync()
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }
}