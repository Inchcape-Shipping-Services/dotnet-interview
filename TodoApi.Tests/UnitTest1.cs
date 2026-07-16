using Xunit;
using TodoApi.Services;
using TodoApi.Models;
using TodoApi.Controllers;
using TodoApi.Interfaces;
using Moq;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace TodoApi.Tests;

public class UnitTest1
{

    private readonly Mock<ITodoService> _serviceMock; 
    private readonly TodoController _controller; 
    public UnitTest1() 
    { 
        _serviceMock = new Mock<ITodoService>();
        _controller = new TodoController(_serviceMock.Object); 
    } 
    
    [Fact] 
    public async Task CreateTodo_ReturnsOkResult() 
    {          
        var todo = new Todo { Id = 1, Title = "Create ToDo", Description = "Create the ToDo item", IsCompleted = false };
        _serviceMock .Setup(s => s.CreateTodo(It.IsAny<Todo>())) .ReturnsAsync(true); 

        var result = await _controller.CreateTodo(todo);  
        var okResult = Assert.IsType<OkObjectResult>(result);          
        Assert.Equal(200, okResult.StatusCode ?? 200);

        var value = okResult.Value!;
        var message = value.GetType().GetProperty("message")?.GetValue(value)?.ToString();
        Assert.Equal("Todo Added Successfully", message);
    } 

    [Fact] 
    public async Task GetTodo_ReturnsOk_WhenTodoExists() 
    { 
        var todo = new Todo { Id = 1, Title = "Read ToDo", Description = "Read the ToDo list", IsCompleted = false };
        _serviceMock .Setup(s => s.GetTodoById(1)) .ReturnsAsync(todo); 
        var result = await _controller.GetTodo(1); 
        var okResult = Assert.IsType<OkObjectResult>(result); 
        Assert.Equal(todo, okResult.Value); 
    } 

    [Fact] 
    public async Task GetTodo_ReturnsNotFound_WhenTodoMissing() 
    {        
        _serviceMock .Setup(s => s.GetTodoById(100)) .ReturnsAsync((Todo?)null); 
        var result = await _controller.GetTodo(100); 
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result); 
        Assert.Equal(404, notFoundResult.StatusCode ?? 404);
        var value = notFoundResult.Value!;
        var message = value.GetType().GetProperty("message")?.GetValue(value)?.ToString();
    
        Assert.Equal("Todo with Id 100 was not found.", message);
    } 

    [Fact]
    public async Task UpdateTodo_ReturnsOk_WhenTodoUpdated()
   {
        var request = new UpdateTodoRequest
        {
            Id = 1,
            Title = "Updated ToDo",
            Description = "Updated ToDo Description",
            IsCompleted = true
        };

        var existingTodo = new Todo
        {
            Id = 1,
            Title = "Old ToDo",
            Description = "Old ToDo Description",
            IsCompleted = false
        };

        _serviceMock.Setup(s => s.GetTodoById(1)).ReturnsAsync(existingTodo);
        _serviceMock.Setup(s => s.UpdateTodo(1, It.IsAny<Todo>())).ReturnsAsync(true);
    
        var result = await _controller.UpdateTodo(request);
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode ?? 200);

        var value = okResult.Value!;
        var message = value.GetType().GetProperty("message")?.GetValue(value)?.ToString();
        Assert.Equal("Todo Updated Successfully", message);
    }

    [Fact] 
    public async Task DeleteTodo_ReturnsBadRequest_WhenIdIsZero() 
    { 
        var result = await _controller.DeleteTodo(0); 
        Assert.IsType<BadRequestObjectResult>(result); 
    } 

    [Fact] 
    public async Task DeleteTodo_ReturnsNotFound_WhenTodoMissing() 
    { 
        _serviceMock .Setup(s => s.DeleteTodo(10)) .ReturnsAsync(false); 
        var result = await _controller.DeleteTodo(10); 
        Assert.IsType<NotFoundObjectResult>(result); 
    } 

    [Fact] 
    public async Task DeleteTodo_ReturnsOk_WhenDeleted() 
    { 
        _serviceMock .Setup(s => s.DeleteTodo(1)) .ReturnsAsync(true); 
        var result = await _controller.DeleteTodo(1); 
        Assert.IsType<OkObjectResult>(result); 
    }
}
