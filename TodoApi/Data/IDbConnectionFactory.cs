using Microsoft.Data.Sqlite;

namespace TodoApi.Data;

public interface IDbConnectionFactory
{
    Task<SqliteConnection> CreateConnectionAsync();
}