using Moq;
using TodoApi.DTOs;
using TodoApi.Exceptions;
using TodoApi.Mappers;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;

namespace TodoApi.Tests.Services;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepository> _repositoryMock;
    private readonly Mock<ITodoMapper> _mapperMock;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _repositoryMock = new Mock<ITodoRepository>();
        _mapperMock = new Mock<ITodoMapper>();
        _service = new TodoService(_repositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task CreateAsync_GivenValidRequest_WhenServiceCalled_ThenReturnsTodoResponse()
    {
        var request = new CreateTodoRequest { Title = "Test Todo", Description = "Test Description", IsCompleted = false };
        var domainTodo = new Todo { Title = "Test Todo", Description = "Test Description", IsCompleted = false };
        var createdTodo = new Todo { Id = 1, Title = "Test Todo", Description = "Test Description", IsCompleted = false, CreatedAt = DateTime.UtcNow };
        var expectedResponse = new TodoResponse { Id = 1, Title = "Test Todo", Description = "Test Description", IsCompleted = false, CreatedAt = createdTodo.CreatedAt };

        _mapperMock.Setup(x => x.ToDomain(request)).Returns(domainTodo);
        _repositoryMock.Setup(x => x.CreateAsync(domainTodo)).ReturnsAsync(createdTodo);
        _mapperMock.Setup(x => x.ToResponse(createdTodo)).Returns(expectedResponse);

        var result = await _service.CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Todo", result.Title);
        _repositoryMock.Verify(x => x.CreateAsync(domainTodo), Times.Once);
        _mapperMock.Verify(x => x.ToDomain(request), Times.Once);
        _mapperMock.Verify(x => x.ToResponse(createdTodo), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_GivenTodosExist_WhenServiceCalled_ThenReturnsListOfTodoResponses()
    {
        var todos = new List<Todo>
        {
            new() { Id = 1, Title = "Todo 1", IsCompleted = false, CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Title = "Todo 2", IsCompleted = true, CreatedAt = DateTime.UtcNow }
        };
        var expectedResponses = new List<TodoResponse>
        {
            new() { Id = 1, Title = "Todo 1", IsCompleted = false },
            new() { Id = 2, Title = "Todo 2", IsCompleted = true }
        };

        _repositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(todos);
        _mapperMock.Setup(x => x.ToResponseList(todos)).Returns(expectedResponses);

        var result = await _service.GetAllAsync();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        _repositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
        _mapperMock.Verify(x => x.ToResponseList(todos), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_GivenValidId_WhenTodoExists_ThenReturnsTodoResponse()
    {
        var id = 1;
        var todo = new Todo { Id = id, Title = "Test Todo", IsCompleted = false, CreatedAt = DateTime.UtcNow };
        var expectedResponse = new TodoResponse { Id = id, Title = "Test Todo", IsCompleted = false };

        _repositoryMock.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(todo);
        _mapperMock.Setup(x => x.ToResponse(todo)).Returns(expectedResponse);

        var result = await _service.GetByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal(id, result!.Id);
        _repositoryMock.Verify(x => x.GetByIdAsync(id), Times.Once);
        _mapperMock.Verify(x => x.ToResponse(todo), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_GivenValidId_WhenTodoDoesNotExist_ThenReturnsNull()
    {
        var id = 999;

        _repositoryMock.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Todo?)null);

        var result = await _service.GetByIdAsync(id);

        Assert.Null(result);
        _repositoryMock.Verify(x => x.GetByIdAsync(id), Times.Once);
        _mapperMock.Verify(x => x.ToResponse(It.IsAny<Todo>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_GivenValidRequest_WhenTodoExists_ThenReturnsUpdatedTodoResponse()
    {
        var id = 1;
        var request = new UpdateTodoRequest { Id = id, Title = "Updated Todo", Description = "Updated Description", IsCompleted = true };
        var existingTodo = new Todo { Id = id, Title = "Original", Description = "Original Desc", IsCompleted = false, CreatedAt = DateTime.UtcNow };
        var updatedDomainTodo = new Todo { Title = "Updated Todo", Description = "Updated Description", IsCompleted = true };
        var updatedTodo = new Todo { Id = id, Title = "Updated Todo", Description = "Updated Description", IsCompleted = true, CreatedAt = existingTodo.CreatedAt };
        var expectedResponse = new TodoResponse { Id = id, Title = "Updated Todo", Description = "Updated Description", IsCompleted = true };

        _repositoryMock.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(existingTodo);
        _mapperMock.Setup(x => x.ToDomain(request)).Returns(updatedDomainTodo);
        _repositoryMock.Setup(x => x.UpdateAsync(id, updatedDomainTodo)).ReturnsAsync(updatedTodo);
        _mapperMock.Setup(x => x.ToResponse(It.Is<Todo>(t => t.Id == id && t.CreatedAt == existingTodo.CreatedAt))).Returns(expectedResponse);

        var result = await _service.UpdateAsync(id, request);

        Assert.NotNull(result);
        Assert.Equal("Updated Todo", result.Title);
        Assert.True(result.IsCompleted);
        _repositoryMock.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repositoryMock.Verify(x => x.UpdateAsync(id, updatedDomainTodo), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_GivenValidRequest_WhenTodoDoesNotExist_ThenThrowsTodoNotFoundException()
    {
        var id = 999;
        var request = new UpdateTodoRequest { Id = id, Title = "Updated Todo", IsCompleted = true };

        _repositoryMock.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Todo?)null);

        await Assert.ThrowsAsync<TodoNotFoundException>(() => _service.UpdateAsync(id, request));
        _repositoryMock.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repositoryMock.Verify(x => x.UpdateAsync(It.IsAny<int>(), It.IsAny<Todo>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_GivenValidId_WhenTodoExists_ThenReturnsTrue()
    {
        var id = 1;
        var existingTodo = new Todo { Id = id, Title = "Test Todo", IsCompleted = false, CreatedAt = DateTime.UtcNow };

        _repositoryMock.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(existingTodo);
        _repositoryMock.Setup(x => x.DeleteAsync(id)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(id);

        Assert.True(result);
        _repositoryMock.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repositoryMock.Verify(x => x.DeleteAsync(id), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_GivenValidId_WhenTodoDoesNotExist_ThenReturnsFalse()
    {
        var id = 999;

        _repositoryMock.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Todo?)null);

        var result = await _service.DeleteAsync(id);

        Assert.False(result);
        _repositoryMock.Verify(x => x.GetByIdAsync(id), Times.Once);
        _repositoryMock.Verify(x => x.DeleteAsync(It.IsAny<int>()), Times.Never);
    }
}