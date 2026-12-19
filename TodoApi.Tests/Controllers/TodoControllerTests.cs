using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TodoApi.Controllers;
using TodoApi.Dtos;
using TodoApi.Services;

namespace TodoApi.Tests.Controllers;

public class TodoControllerTests
{
    private readonly Mock<ITodoService> _serviceMock;
    private readonly Mock<ILogger<TodoController>> _loggerMock;
    private readonly TodoController _controller;

    public TodoControllerTests()
    {
        _serviceMock = new Mock<ITodoService>();
        _loggerMock = new Mock<ILogger<TodoController>>();

        _controller = new TodoController(
            _serviceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CreateTodo_ReturnsCreated()
    {
        var request = new CreateTodoRequestDto
        {
            Title = "Test"
        };

        var response = new TodoOutputDto
        {
            Id = 1,
            Title = "Test"
        };

        _serviceMock
            .Setup(x => x.CreateAsync(request))
            .ReturnsAsync(response);

        var result = await _controller.CreateTodo(request);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetTodo_ReturnsOk()
    {
        var todo = new TodoOutputDto
        {
            Id = 1,
            Title = "Todo"
        };

        _serviceMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(todo);

        var result = await _controller.GetTodoById(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        var todos = new List<TodoOutputDto>
        {
            new() { Id=1, Title="Todo1"},
            new() { Id=2, Title="Todo2"}
        };

        _serviceMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(todos);

        var result = await _controller.GetAllTodos();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        _serviceMock
            .Setup(x => x.DeleteAsync(1))
            .Returns(Task.FromResult(true));

        var result = await _controller.DeleteTodo(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsOk()
    {
        var request = new UpdateTodoRequestDto
        {
            Title = "Updated"
        };

        var updatedTodo = new TodoOutputDto
        {
            Id = 1,
            Title = "Updated",
            Description = "Updated Description",
            IsCompleted = true
        };

        _serviceMock
            .Setup(x => x.UpdateAsync(request.Id, request))
            .ReturnsAsync(updatedTodo);

        var result = await _controller.UpdateTodo(request);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetTodoById_ReturnsNotFound_WhenTodoDoesNotExist()
    {
        _serviceMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((TodoOutputDto?)null);

        var result = await _controller.GetTodoById(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task CreateTodo_ReturnsNotFound_WhenServiceReturnsNull()
    {
        var request = new CreateTodoRequestDto
        {
            Title = "Test"
        };

        _serviceMock
            .Setup(x => x.CreateAsync(request))
            .ReturnsAsync((TodoOutputDto?)null);

        var result = await _controller.CreateTodo(request);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task DeleteTodo_ShouldThrow_WhenTodoNotFound()
    {
        _serviceMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _controller.DeleteTodo(1));
    }

    [Fact]
    public async Task GetAllTodos_ReturnsEmptyList()
    {
        _serviceMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<TodoOutputDto>());

        var result = await _controller.GetAllTodos();

        var ok = Assert.IsType<OkObjectResult>(result);

        var todos = Assert.IsAssignableFrom<List<TodoOutputDto>>(ok.Value);

        Assert.Empty(todos);
    }
}