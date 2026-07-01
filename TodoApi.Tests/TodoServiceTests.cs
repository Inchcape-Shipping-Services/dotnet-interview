using Microsoft.Data.Sqlite;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class TodoServiceTests : IDisposable
{
    private readonly TodoService _service;
    private readonly SqliteConnection _keepAliveConnection;

    public TodoServiceTests()
    {
        var dbName = Guid.NewGuid().ToString("N");
        var connectionString = $"Data Source={dbName};Mode=Memory;Cache=Shared";

        _keepAliveConnection = new SqliteConnection(connectionString);
        _keepAliveConnection.Open();

        _service = new TodoService(connectionString);
        _service.InitializeDatabase();
    }

    public void Dispose()
    {
        _keepAliveConnection.Close();
        _keepAliveConnection.Dispose();
    }

    [Fact]
    public void CreateTodo_WithValidData_ReturnsCreatedTodoWithId()
    {
        var todo = new Todo { Title = "Buy groceries", Description = "Milk, eggs, bread" };

        var result = _service.CreateTodo(todo);

        Assert.True(result.Id > 0);
        Assert.Equal("Buy groceries", result.Title);
        Assert.Equal("Milk, eggs, bread", result.Description);
        Assert.False(result.IsCompleted);
        Assert.NotEqual(default, result.CreatedAt);
    }

    [Fact]
    public void CreateTodo_WithNullDescription_Succeeds()
    {
        var todo = new Todo { Title = "No description" };

        var result = _service.CreateTodo(todo);

        Assert.True(result.Id > 0);
        Assert.Null(result.Description);
    }

    [Fact]
    public void CreateTodo_WithSqlInjectionAttempt_DoesNotExecuteInjectedSql()
    {
        var todo = new Todo { Title = "'; DROP TABLE Todos; --", Description = "test" };

        var result = _service.CreateTodo(todo);

        Assert.True(result.Id > 0);
        var all = _service.GetAllTodos();
        Assert.Single(all);
        Assert.Equal("'; DROP TABLE Todos; --", all[0].Title);
    }

    [Fact]
    public void GetAllTodos_WhenEmpty_ReturnsEmptyList()
    {
        var result = _service.GetAllTodos();

        Assert.Empty(result);
    }

    [Fact]
    public void GetAllTodos_WithMultipleTodos_ReturnsAll()
    {
        _service.CreateTodo(new Todo { Title = "First" });
        _service.CreateTodo(new Todo { Title = "Second" });

        var result = _service.GetAllTodos();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetTodoById_WithExistingId_ReturnsTodo()
    {
        var created = _service.CreateTodo(new Todo { Title = "Find me", Description = "Here" });

        var result = _service.GetTodoById(created.Id);

        Assert.NotNull(result);
        Assert.Equal("Find me", result.Title);
        Assert.Equal("Here", result.Description);
    }

    [Fact]
    public void GetTodoById_WithNonExistentId_ReturnsNull()
    {
        var result = _service.GetTodoById(999);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateTodo_WithExistingId_UpdatesFields()
    {
        var created = _service.CreateTodo(new Todo { Title = "Original", Description = "Old" });

        _service.UpdateTodo(created.Id, new Todo
        {
            Title = "Updated",
            Description = "New description",
            IsCompleted = true
        });

        var fetched = _service.GetTodoById(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal("Updated", fetched.Title);
        Assert.Equal("New description", fetched.Description);
        Assert.True(fetched.IsCompleted);
    }

    [Fact]
    public void UpdateTodo_WithNonExistentId_ReturnsNull()
    {
        var result = _service.UpdateTodo(999, new Todo { Title = "Ghost" });

        Assert.Null(result);
    }

    [Fact]
    public void DeleteTodo_WithExistingId_ReturnsTrueAndRemovesTodo()
    {
        var created = _service.CreateTodo(new Todo { Title = "Delete me" });

        var result = _service.DeleteTodo(created.Id);

        Assert.True(result);
        Assert.Null(_service.GetTodoById(created.Id));
    }

    [Fact]
    public void DeleteTodo_WithNonExistentId_ReturnsFalse()
    {
        var result = _service.DeleteTodo(999);

        Assert.False(result);
    }
}
