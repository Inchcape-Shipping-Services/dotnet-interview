using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Repositories;

public class TodoRepository(IDbConnectionFactory connectionFactory) : ITodoRepository
{
    public async Task<Todo> CreateAsync(Todo todo)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Todos (Title, Description, IsCompleted, CreatedAt)
            VALUES ($title, $description, $isCompleted, $createdAt);
            SELECT last_insert_rowid();";

        command.Parameters.AddWithValue("$title", todo.Title);
        command.Parameters.AddWithValue("$description", todo.Description ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$isCompleted", todo.IsCompleted ? 1 : 0);
        command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("o"));

        var id = Convert.ToInt32(await command.ExecuteScalarAsync());
        todo.Id = id;
        todo.CreatedAt = DateTime.UtcNow;
        return todo;
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        var todos = new List<Todo>();
        using var connection = await connectionFactory.CreateConnectionAsync();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Description, IsCompleted, CreatedAt FROM Todos";

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            todos.Add(new Todo
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                IsCompleted = reader.GetInt32(3) == 1,
                CreatedAt = DateTime.Parse(reader.GetString(4))
            });
        }

        return todos;
    }

    public async Task<Todo?> GetByIdAsync(int id)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Description, IsCompleted, CreatedAt FROM Todos WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Todo
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                IsCompleted = reader.GetInt32(3) == 1,
                CreatedAt = DateTime.Parse(reader.GetString(4))
            };
        }

        return null;
    }

    public async Task<Todo> UpdateAsync(int id, Todo todo)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();

        var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Todos
            SET Title = $title, Description = $description, IsCompleted = $isCompleted
            WHERE Id = $id";

        command.Parameters.AddWithValue("$title", todo.Title);
        command.Parameters.AddWithValue("$description", todo.Description ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("$isCompleted", todo.IsCompleted ? 1 : 0);
        command.Parameters.AddWithValue("$id", id);

        await command.ExecuteNonQueryAsync();

        todo.Id = id;
        return todo;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();

        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Todos WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }
}