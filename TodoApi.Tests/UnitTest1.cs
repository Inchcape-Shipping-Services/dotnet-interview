using Xunit;
using TodoApi.Services;
using TodoApi.Models;
using TodoApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace TodoApi.Tests;

public class TodoServiceTests
{
    private readonly ITodoService _service;

    public TodoServiceTests()
    {
        InitializeTestDatabase();
        _service = new TodoService();
    }

    private void InitializeTestDatabase()
    {
        var connectionString = "Data Source=todos.db";
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Todos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT,
                IsCompleted INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL
            )
        ";
        command.ExecuteNonQuery();
    }

    [Fact]
    public void CreateTodo_WithValidData_ReturnsCreatedTodo()
    {
        var todo = new Todo
        {
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = false
        };

        var result = _service.CreateTodo(todo);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("Test Todo", result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.False(result.IsCompleted);
    }

    [Fact]
    public void CreateTodo_WithNullDescription_CreatesSuccessfully()
    {
        var todo = new Todo
        {
            Title = "Todo Without Description",
            Description = null,
            IsCompleted = false
        };

        var result = _service.CreateTodo(todo);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public void GetAllTodos_ReturnsListOfTodos()
    {
        _service.CreateTodo(new Todo { Title = "Todo 1", Description = "Desc 1" });
        _service.CreateTodo(new Todo { Title = "Todo 2", Description = "Desc 2" });

        var todos = _service.GetAllTodos();

        Assert.NotNull(todos);
        Assert.True(todos.Count >= 2);
    }

    [Fact]
    public void GetTodoById_WithExistingId_ReturnsTodo()
    {
        var created = _service.CreateTodo(new Todo { Title = "Find Me", Description = "Test" });

        var result = _service.GetTodoById(created.Id);

        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Find Me", result.Title);
    }

    [Fact]
    public void GetTodoById_WithNonExistentId_ReturnsNull()
    {
        var result = _service.GetTodoById(999999);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateTodo_WithValidData_UpdatesSuccessfully()
    {
        var created = _service.CreateTodo(new Todo { Title = "Original", Description = "Original Desc" });

        var updated = _service.UpdateTodo(created.Id, new Todo
        {
            Title = "Updated Title",
            Description = "Updated Description",
            IsCompleted = true
        });

        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal("Updated Description", updated.Description);
        Assert.True(updated.IsCompleted);

        var fetched = _service.GetTodoById(created.Id);
        Assert.Equal("Updated Title", fetched.Title);
    }

    [Fact]
    public void DeleteTodo_WithExistingId_ReturnsTrue()
    {
        var created = _service.CreateTodo(new Todo { Title = "To Delete", Description = "Delete me" });

        var result = _service.DeleteTodo(created.Id);

        Assert.True(result);
        Assert.Null(_service.GetTodoById(created.Id));
    }

    [Fact]
    public void DeleteTodo_WithNonExistentId_ReturnsFalse()
    {
        var result = _service.DeleteTodo(999999);

        Assert.False(result);
    }
}

public class TodoControllerTests
{
    private readonly TodoController _controller;
    private readonly ITodoService _service;

    public TodoControllerTests()
    {
        InitializeTestDatabase();
        _service = new TodoService();
        _controller = new TodoController(_service);
    }

    private void InitializeTestDatabase()
    {
        var connectionString = "Data Source=todos.db";
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Todos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT,
                IsCompleted INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL
            )
        ";
        command.ExecuteNonQuery();
    }

    [Fact]
    public void CreateTodo_WithValidData_ReturnsCreatedAtAction()
    {
        var todo = new Todo { Title = "Controller Test", Description = "Test" };

        var result = _controller.CreateTodo(todo);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var returnedTodo = Assert.IsType<Todo>(createdResult.Value);
        Assert.Equal("Controller Test", returnedTodo.Title);
    }

    [Fact]
    public void CreateTodo_WithEmptyTitle_ReturnsBadRequest()
    {
        var todo = new Todo { Title = "", Description = "Test" };

        var result = _controller.CreateTodo(todo);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void CreateTodo_WithNullTodo_ReturnsBadRequest()
    {
        var result = _controller.CreateTodo(null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void GetAllTodos_ReturnsOkWithList()
    {
        var result = _controller.GetAllTodos();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.IsAssignableFrom<List<Todo>>(okResult.Value);
    }

    [Fact]
    public void GetTodoById_WithExistingId_ReturnsOk()
    {
        var created = _service.CreateTodo(new Todo { Title = "Test", Description = "Test" });

        var result = _controller.GetTodoById(created.Id);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var todo = Assert.IsType<Todo>(okResult.Value);
        Assert.Equal(created.Id, todo.Id);
    }

    [Fact]
    public void GetTodoById_WithNonExistentId_ReturnsNotFound()
    {
        var result = _controller.GetTodoById(999999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void UpdateTodo_WithValidData_ReturnsOk()
    {
        var created = _service.CreateTodo(new Todo { Title = "Original", Description = "Test" });
        var updateRequest = new UpdateTodoRequest
        {
            Title = "Updated",
            Description = "Updated Desc",
            IsCompleted = true
        };

        var result = _controller.UpdateTodo(created.Id, updateRequest);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var todo = Assert.IsType<Todo>(okResult.Value);
        Assert.Equal("Updated", todo.Title);
    }

    [Fact]
    public void UpdateTodo_WithNonExistentId_ReturnsNotFound()
    {
        var updateRequest = new UpdateTodoRequest { Title = "Updated", Description = "Test" };

        var result = _controller.UpdateTodo(999999, updateRequest);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void UpdateTodo_WithEmptyTitle_ReturnsBadRequest()
    {
        var created = _service.CreateTodo(new Todo { Title = "Test", Description = "Test" });
        var updateRequest = new UpdateTodoRequest { Title = "", Description = "Test" };

        var result = _controller.UpdateTodo(created.Id, updateRequest);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void DeleteTodo_WithExistingId_ReturnsNoContent()
    {
        var created = _service.CreateTodo(new Todo { Title = "To Delete", Description = "Test" });

        var result = _controller.DeleteTodo(created.Id);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void DeleteTodo_WithNonExistentId_ReturnsNotFound()
    {
        var result = _controller.DeleteTodo(999999);

        Assert.IsType<NotFoundResult>(result);
    }
}
