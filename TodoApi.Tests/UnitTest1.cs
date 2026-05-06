using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class TodoServiceTests : IDisposable
{
    private readonly string _databasePath;
    private readonly TodoDbContext _dbContext;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseSqlite($"Data Source={_databasePath}")
            .Options;

        _dbContext = new TodoDbContext(options);
        _dbContext.Database.EnsureCreated();

        _service = new TodoService(_dbContext);
    }

    [Fact]
    public async Task CreateTodoAsync_ShouldPersistAndReturnTodo()
    {
        var created = await _service.CreateTodoAsync(new CreateTodoRequest
        {
            Title = "Write tests",
            Description = "Add positive and negative scenarios",
            IsCompleted = false
        });

        Assert.True(created.Id > 0);

        var fromDb = await _service.GetTodoByIdAsync(created.Id);
        Assert.NotNull(fromDb);
        Assert.Equal("Write tests", fromDb!.Title);
    }

    [Fact]
    public async Task GetAllTodosAsync_ShouldReturnAllTodos()
    {
        await _service.CreateTodoAsync(new CreateTodoRequest
        {
            Title = "Task 1",
            Description = "First task",
            IsCompleted = false
        });

        await _service.CreateTodoAsync(new CreateTodoRequest
        {
            Title = "Task 2",
            Description = "Second task",
            IsCompleted = true
        });

        var todos = await _service.GetAllTodosAsync();

        Assert.Equal(2, todos.Count);
        Assert.Contains(todos, todo => todo.Title == "Task 1");
        Assert.Contains(todos, todo => todo.Title == "Task 2");
    }

    [Fact]
    public async Task GetTodoByIdAsync_ShouldReturnNull_WhenTodoDoesNotExist()
    {
        var result = await _service.GetTodoByIdAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTodoAsync_ShouldReturnUpdatedTodo_WhenTodoExists()
    {
        var created = await _service.CreateTodoAsync(new CreateTodoRequest
        {
            Title = "Original title",
            Description = "Original description",
            IsCompleted = false
        });

        var updated = await _service.UpdateTodoAsync(created.Id, new UpdateTodoRequest
        {
            Title = "Updated title",
            Description = "Updated description",
            IsCompleted = true
        });

        Assert.NotNull(updated);
        Assert.Equal("Updated title", updated!.Title);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public async Task UpdateTodoAsync_ShouldReturnNull_WhenTodoDoesNotExist()
    {
        var result = await _service.UpdateTodoAsync(9999, new UpdateTodoRequest
        {
            Title = "Missing",
            Description = "Missing",
            IsCompleted = false
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteTodoAsync_ShouldReturnFalse_WhenTodoDoesNotExist()
    {
        var deleted = await _service.DeleteTodoAsync(9999);

        Assert.False(deleted);
    }

    [Fact]
    public async Task DeleteTodoAsync_ShouldRemoveTodo_WhenTodoExists()
    {
        var created = await _service.CreateTodoAsync(new CreateTodoRequest
        {
            Title = "Delete me",
            Description = "Delete flow",
            IsCompleted = false
        });

        var deleted = await _service.DeleteTodoAsync(created.Id);
        var afterDelete = await _service.GetTodoByIdAsync(created.Id);

        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task CreateTodoAsync_ShouldThrow_WhenTitleIsEmpty()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateTodoAsync(new CreateTodoRequest
        {
            Title = " ",
            Description = "Invalid",
            IsCompleted = false
        }));
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}
