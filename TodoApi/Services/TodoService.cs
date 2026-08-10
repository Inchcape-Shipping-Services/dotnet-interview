
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly TodoDbContext _db;
        private readonly ILogger<TodoService> _logger;

        public TodoService(TodoDbContext db, ILogger<TodoService>? logger = null)
        {
            _db = db;
            _logger = logger ?? NullLogger<TodoService>.Instance;
        }

        public async Task<Todo> CreateTodoAsync(Todo todo)
        {
            todo.CreatedAt = DateTime.UtcNow;
            await _db.Todos.AddAsync(todo);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created Todo {Id} Title={Title}", todo.Id, todo.Title);
            return todo;
        }

        public async Task<List<Todo>> GetAllTodosAsync()
        {
            _logger.LogDebug("Retrieving all todos");
            var list = await _db.Todos.AsNoTracking().ToListAsync();
            _logger.LogInformation("Retrieved {Count} todos", list.Count);
            return list;
        }

        public async Task<Todo?> GetTodoByIdAsync(int id)
        {
            _logger.LogDebug("Retrieving todo by id {Id}", id);
            var todo = await _db.Todos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
            if (todo == null)
                _logger.LogInformation("Todo {Id} not found", id);
            else
                _logger.LogInformation("Found Todo {Id}", id);
            return todo;
        }

        public async Task<Todo> UpdateTodoAsync(int id, Todo todo)
        {
            var existing = await _db.Todos.FindAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Update attempted for non-existing Todo {Id}", id);
                return todo; // caller checks existence
            }

            existing.Title = todo.Title;
            existing.Description = todo.Description;
            existing.IsCompleted = todo.IsCompleted;

            _db.Todos.Update(existing);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Updated Todo {Id}", id);
            return existing;
        }

        public async Task<bool> DeleteTodoAsync(int id)
        {
            var existing = await _db.Todos.FindAsync(id);
            if (existing == null)
            {
                _logger.LogInformation("Delete attempted for non-existing Todo {Id}", id);
                return false;
            }

            _db.Todos.Remove(existing);
            var rows = await _db.SaveChangesAsync();
            var deleted = rows > 0;
            if (deleted)
                _logger.LogInformation("Deleted Todo {Id}", id);
            return deleted;
        }
    }
}

