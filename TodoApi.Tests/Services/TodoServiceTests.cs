using Microsoft.Extensions.Logging;
using Moq;
using TodoApi.Dtos;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;

namespace TodoApi.Tests.Services;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepository> _repositoryMock;
    private readonly Mock<ILogger<TodoService>> _loggerMock;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _repositoryMock = new Mock<ITodoRepository>();
        _loggerMock = new Mock<ILogger<TodoService>>();

        _service = new TodoService(
            _repositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateTodo_WhenRequestIsValid()
    {
        var request = new CreateTodoRequestDto
        {
            Title = "Learn Unit Testing",
            Description = "Using xUnit"
        };

        var todo = new Todo
        {
            Id = 1,
            Title = request.Title,
            Description = request.Description,
            IsCompleted = false
        };

        _repositoryMock.Setup(x => x.CreateAsync(It.IsAny<CreateTodoRequestDto>())).ReturnsAsync(todo);

        var result = await _service.CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal(request.Title, result.Title);

        _repositoryMock.Verify(
            x => x.CreateAsync(It.IsAny<CreateTodoRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTodo_WhenTodoExists()
    {
        var todo = new Todo
        {
            Id = 1,
            Title = "Test"
        };

        _repositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(todo);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTodoDoesNotExist()
    {
        _repositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Todo?)null);

        var result = await _service.GetByIdAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnTodos()
    {
        var todos = new List<Todo>
        {
            new() { Id = 1, Title = "Todo1"},
            new() { Id = 2, Title = "Todo2"}
        };

        _repositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(todos);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task DeleteAsync_ShouldCallRepository()
    {
        _repositoryMock
            .Setup(x => x.DeleteAsync(1))
            .Returns(Task.FromResult(true));

        await _service.DeleteAsync(1);

        _repositoryMock.Verify(
            x => x.DeleteAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldCallRepository()
    {
        var request = new UpdateTodoRequestDto
        {
            Title = "Updated",
            Description = "Updated Description",
            IsCompleted = true
        };

        var todo = new Todo
        {
            Id = 1,
            Title = request.Title,
            Description = request.Description,
            IsCompleted = false
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(todo);

        await _service.UpdateAsync(1, request);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                1,
                It.IsAny<UpdateTodoRequestDto>()),
            Times.Once);
    }
}