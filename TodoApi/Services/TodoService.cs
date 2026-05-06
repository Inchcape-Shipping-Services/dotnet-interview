using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly TodoDbContext _dbContext;

    public TodoService(TodoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Todo> CreateTodoAsync(CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.", nameof(request.Title));
        }

        var todo = new Todo
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            IsCompleted = request.IsCompleted,
            CreatedAt = DateTime.UtcNow
        };

        await _dbContext.Todos.AddAsync(todo);
        await _dbContext.SaveChangesAsync();

        return todo;
    }

    public async Task<IReadOnlyList<Todo>> GetAllTodosAsync()
    {
        return await _dbContext.Todos
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<Todo?> GetTodoByIdAsync(int id)
    {
        return await _dbContext.Todos.FindAsync(id);
    }

    public async Task<Todo?> UpdateTodoAsync(int id, UpdateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.", nameof(request.Title));
        }

        var todo = await _dbContext.Todos.FindAsync(id);
        if (todo is null)
        {
            return null;
        }

        todo.Title = request.Title.Trim();
        todo.Description = request.Description?.Trim() ?? string.Empty;
        todo.IsCompleted = request.IsCompleted;

        await _dbContext.SaveChangesAsync();
        return todo;
    }

    public async Task<bool> DeleteTodoAsync(int id)
    {
        var todo = await _dbContext.Todos.FindAsync(id);
        if (todo is null)
        {
            return false;
        }

        _dbContext.Todos.Remove(todo);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
