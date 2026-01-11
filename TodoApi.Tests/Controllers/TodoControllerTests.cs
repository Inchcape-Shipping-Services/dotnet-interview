using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.DTOs;
using TodoApi.Exceptions;
using TodoApi.Services;

namespace TodoApi.Tests.Controllers;

public class TodoControllerTests
{
    private readonly Mock<ITodoService> _serviceMock;
    private readonly Mock<IValidationService> _validationServiceMock;
    private readonly TodoController _controller;

    public TodoControllerTests()
    {
        _serviceMock = new Mock<ITodoService>();
        _validationServiceMock = new Mock<IValidationService>();
        _controller = new TodoController(_serviceMock.Object, _validationServiceMock.Object);
    }

    [Fact]
    public async Task CreateTodo_GivenValidRequest_WhenServiceSucceeds_ThenReturnsOkWithTodoResponse()
    {
        var request = new CreateTodoRequest { Title = "Test Todo", Description = "Test Description" };
        var expectedResponse = new TodoResponse { Id = 1, Title = "Test Todo", Description = "Test Description" };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.CreateAsync(request)).ReturnsAsync(expectedResponse);

        var result = await _controller.CreateTodo(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedResponse.Id, ((TodoResponse)okResult.Value!).Id);
        Assert.Equal(expectedResponse.Title, ((TodoResponse)okResult.Value!).Title);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task GetTodo_GivenRequestWithId_WhenTodoExists_ThenReturnsOkWithTodoResponse()
    {
        var request = new GetTodoRequest { Id = 1 };
        var expectedResponse = new TodoResponse { Id = 1, Title = "Test Todo" };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(expectedResponse);

        var result = await _controller.GetTodo(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedResponse.Id, ((TodoResponse)okResult.Value!).Id);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetTodo_GivenRequestWithId_WhenTodoDoesNotExist_ThenReturnsNotFound()
    {
        var request = new GetTodoRequest { Id = 999 };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((TodoResponse?)null);

        var result = await _controller.GetTodo(request);

        Assert.IsType<NotFoundResult>(result);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetTodo_GivenRequestWithoutId_WhenServiceSucceeds_ThenReturnsOkWithList()
    {
        var request = new GetTodoRequest { Id = null };
        var expectedResponses = new List<TodoResponse>
        {
            new() { Id = 1, Title = "Todo 1" },
            new() { Id = 2, Title = "Todo 2" }
        };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.GetAllAsync()).ReturnsAsync(expectedResponses);

        var result = await _controller.GetTodo(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var responseList = Assert.IsType<List<TodoResponse>>(okResult.Value, exactMatch: false);
        Assert.Equal(2, responseList.Count);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateTodo_GivenValidRequest_WhenTodoExists_ThenReturnsOkWithUpdatedTodoResponse()
    {
        var request = new UpdateTodoRequest { Id = 1, Title = "Updated Todo", IsCompleted = true };
        var expectedResponse = new TodoResponse { Id = 1, Title = "Updated Todo", IsCompleted = true };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.UpdateAsync(1, request)).ReturnsAsync(expectedResponse);

        var result = await _controller.UpdateTodo(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedResponse.Id, ((TodoResponse)okResult.Value!).Id);
        Assert.Equal(expectedResponse.Title, ((TodoResponse)okResult.Value!).Title);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.UpdateAsync(1, request), Times.Once);
    }

    [Fact]
    public async Task UpdateTodo_GivenValidRequest_WhenTodoDoesNotExist_ThenThrowsTodoNotFoundException()
    {
        var request = new UpdateTodoRequest { Id = 999, Title = "Updated Todo" };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.UpdateAsync(999, request)).ThrowsAsync(new TodoNotFoundException(999));

        await Assert.ThrowsAsync<TodoNotFoundException>(() => _controller.UpdateTodo(request));
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.UpdateAsync(999, request), Times.Once);
    }

    [Fact]
    public async Task DeleteTodo_GivenValidId_WhenTodoExists_ThenReturnsOkWithSuccessMessage()
    {
        var request = new DeleteTodoRequest { Id = 1 };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.DeleteTodo(request);

        Assert.IsType<OkObjectResult>(result);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteTodo_GivenValidId_WhenTodoDoesNotExist_ThenReturnsNotFound()
    {
        var request = new DeleteTodoRequest { Id = 999 };

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(new ValidationResult());
        _serviceMock.Setup(x => x.DeleteAsync(999)).ReturnsAsync(false);

        var result = await _controller.DeleteTodo(request);

        Assert.IsType<NotFoundResult>(result);
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.DeleteAsync(999), Times.Once);
    }

    [Fact]
    public async Task CreateTodo_GivenInvalidRequest_WhenValidationFails_ThenThrowsTodoValidationException()
    {
        var request = new CreateTodoRequest { Title = string.Empty };
        var validationResult = new ValidationResult([new ValidationFailure("Title", "Title is required")]);

        _validationServiceMock.Setup(x => x.Validate(request)).Returns(validationResult);

        await Assert.ThrowsAsync<TodoValidationException>(() => _controller.CreateTodo(request));
        _validationServiceMock.Verify(x => x.Validate(request), Times.Once);
        _serviceMock.Verify(x => x.CreateAsync(It.IsAny<CreateTodoRequest>()), Times.Never);
    }
}