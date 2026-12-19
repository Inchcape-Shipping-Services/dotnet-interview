using Microsoft.Data.Sqlite;
using System.Globalization;
using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly string _connectionString;
        public TodoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."); ;
        }

        public async Task<Todo?> CreateAsync(CreateTodoRequestDto todoinputDto)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = $@"
                INSERT INTO Todos (Title, Description, IsCompleted, CreatedAt)
                VALUES (@title,@description,@iscompleted,@createdat);
                SELECT last_insert_rowid();
            ";

            command.Parameters.AddWithValue("@title", todoinputDto.Title);
            command.Parameters.AddWithValue("@description", todoinputDto.Description);
            command.Parameters.AddWithValue("@iscompleted", todoinputDto.IsCompleted);
            command.Parameters.AddWithValue("@createdat", DateTime.UtcNow.ToString("o"));

            var id = Convert.ToInt32(await command.ExecuteScalarAsync());
            return await GetByIdAsync(id) ?? null;
        }

        public async Task<List<Todo>> GetAllAsync()
        {
            var todos = new List<Todo>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Todos";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                todos.Add(new Todo
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Description = reader.GetString(2),
                    IsCompleted = reader.GetInt32(3) == 1,
                    CreatedAt = DateTime.ParseExact(reader.GetString(4),"o",CultureInfo.InvariantCulture)
                });
            }

            return todos;
        }

        public async Task<Todo?> GetByIdAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"SELECT * FROM Todos WHERE Id = @id";

            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Todo
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Description = reader.GetString(2),
                    IsCompleted = reader.GetInt32(3) == 1,
                    CreatedAt = DateTime.ParseExact(reader.GetString(4), "o", CultureInfo.InvariantCulture)
                };
            }

            return null;
        }

        public async Task<Todo?> UpdateAsync(int id, UpdateTodoRequestDto requestdto)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
            UPDATE Todos
            SET Title = @title,
                Description = @description,
                IsCompleted = @isCompleted
            WHERE Id = @id;
";

            command.Parameters.AddWithValue("@title", requestdto.Title);
            command.Parameters.AddWithValue("@description", requestdto.Description);
            command.Parameters.AddWithValue("@isCompleted", requestdto.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
                return null;

            // Reuse your existing method
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"DELETE FROM Todos WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            var deletedId = await command.ExecuteNonQueryAsync();
            return deletedId > 0;
        }
    }
}
