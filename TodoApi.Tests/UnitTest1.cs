using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.Models;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests;

public class TodoControllerTests
{
    private readonly Mock<ITodoService> _todoServiceMock;
    private readonly TodoController _controller;

    public TodoControllerTests()
    {
        _todoServiceMock = new Mock<ITodoService>();
        _controller = new TodoController(_todoServiceMock.Object);
    }

    [Fact]
    public async Task CreateTodo_ReturnsOk()
    {
        // Arrange
        var todo = new Todo
        {
            Id = 1,
            Title = "Test",
            Description = "Test Description",
            IsCompleted = false
        };

        _todoServiceMock
            .Setup(x => x.CreateTodoAsync(It.IsAny<Todo>()))
            .ReturnsAsync(todo);

        // Act
        var result = await _controller.CreateTodo(todo);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedTodo = Assert.IsType<Todo>(okResult.Value);

        Assert.Equal(1, returnedTodo.Id);
        Assert.Equal("Test", returnedTodo.Title);
    }

    [Fact]
    public async Task GetTodoById_ReturnsTodo_WhenExists()
    {
        // Arrange
        var todo = new Todo
        {
            Id = 1,
            Title = "Test"
        };

        _todoServiceMock
            .Setup(x => x.GetTodoByIdAsync(1))
            .ReturnsAsync(todo);

        // Act
        var result = await _controller.GetTodo(new GetTodoRequest { Id = 1 });

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedTodo = Assert.IsType<Todo>(okResult.Value);

        Assert.Equal(1, returnedTodo.Id);
    }

    [Fact]
    public async Task GetTodoById_ReturnsNotFound()
    {
        _todoServiceMock
            .Setup(x => x.GetTodoByIdAsync(100))
            .ReturnsAsync((Todo?)null);

        var result = await _controller.GetTodo(new GetTodoRequest
        {
            Id = 100
        });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAllTodos_ReturnsList()
    {
        var todos = new List<Todo>
        {
            new Todo { Id = 1, Title = "Todo1" },
            new Todo { Id = 2, Title = "Todo2" }
        };

        _todoServiceMock
            .Setup(x => x.GetAllTodosAsync())
            .ReturnsAsync(todos);

        var result = await _controller.GetTodo(new GetTodoRequest());

        var okResult = Assert.IsType<OkObjectResult>(result);

        var returnedTodos = Assert.IsAssignableFrom<List<Todo>>(okResult.Value);

        Assert.Equal(2, returnedTodos.Count);
    }

    [Fact]
    public async Task UpdateTodo_ReturnsOk()
    {
        var updatedTodo = new Todo
        {
            Id = 1,
            Title = "Updated",
            Description = "Updated Description",
            IsCompleted = true
        };

        _todoServiceMock
            .Setup(x => x.GetTodoByIdAsync(1))
            .ReturnsAsync(updatedTodo);

        _todoServiceMock
            .Setup(x => x.UpdateTodoAsync(1, It.IsAny<Todo>()))
            .ReturnsAsync(updatedTodo);

        var request = new UpdateTodoRequest
        {
            Id = 1,
            Title = "Updated",
            Description = "Updated Description",
            IsCompleted = true
        };

        var result = await _controller.UpdateTodo(request);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteTodo_ReturnsOk()
    {
        _todoServiceMock
            .Setup(x => x.DeleteTodoAsync(1))
            .ReturnsAsync(true);

        var result = await _controller.DeleteTodo(new DeleteTodoRequest
        {
            Id = 1
        });

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteTodo_ReturnsNotFound()
    {
        _todoServiceMock
            .Setup(x => x.DeleteTodoAsync(100))
            .ReturnsAsync(false);

        var result = await _controller.DeleteTodo(new DeleteTodoRequest
        {
            Id = 100
        });

        Assert.IsType<NotFoundResult>(result);
    }
}