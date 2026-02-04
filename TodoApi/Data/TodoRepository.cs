using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoRepository : ITodoRepository
{
    private readonly string _connectionString;

    public TodoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("TodoDb") ?? "Data Source=todos.db";
    }

    public async Task<TodoItem> CreateAsync(TodoItem item)
    {
        const string sql = @"
INSERT INTO Todos (Title, Description, IsCompleted, CreatedAt)
VALUES ($title, $description, $isCompleted, $createdAt);
SELECT last_insert_rowid();
";

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$description", (object?)item.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("$isCompleted", item.IsCompleted ? 1 : 0);
        command.Parameters.AddWithValue("$createdAt", item.CreatedAt.ToString("o"));

        var result = await command.ExecuteScalarAsync();
        item.Id = Convert.ToInt32(result);
        return item;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        const string sql = @"SELECT Id, Title, Description, IsCompleted, CreatedAt FROM Todos ORDER BY CreatedAt DESC;";

        var list = new List<TodoItem>();
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(ReadTodo(reader));
        }

        return list;
    }

    public async Task<TodoItem?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT Id, Title, Description, IsCompleted, CreatedAt FROM Todos WHERE Id = $id LIMIT 1;";

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ReadTodo(reader);
        }

        return null;
    }

    public async Task<bool> UpdateAsync(TodoItem item)
    {
        const string sql = @"
UPDATE Todos
SET Title = $title,
    Description = $description,
    IsCompleted = $isCompleted
WHERE Id = $id;
";

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$description", (object?)item.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("$isCompleted", item.IsCompleted ? 1 : 0);
        command.Parameters.AddWithValue("$id", item.Id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"DELETE FROM Todos WHERE Id = $id;";

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    private static TodoItem ReadTodo(SqliteDataReader reader)
    {
        var id = reader.GetInt32(0);
        var title = reader.GetString(1);
        var description = reader.IsDBNull(2) ? null : reader.GetString(2);
        var isCompleted = reader.GetInt32(3) == 1;
        var createdAt = DateTime.Parse(reader.GetString(4), null, System.Globalization.DateTimeStyles.RoundtripKind);

        return new TodoItem
        {
            Id = id,
            Title = title,
            Description = description,
            IsCompleted = isCompleted,
            CreatedAt = createdAt
        };
    }
}
