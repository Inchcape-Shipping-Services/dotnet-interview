using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApi.Controllers;
using TodoApi.Data;
using TodoApi.Interfaces;
using TodoApi.Models;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests;

public class UnitTest1 : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;
    private readonly IToDoServices _service;
    public UnitTest1()
    {
        var services = new ServiceCollection();

        services.AddDbContext<ToDoDbContext>(opts => opts.UseInMemoryDatabase("TestDb"));

        // Register your service implementation
        services.AddScoped<IToDoServices, TodoService>();

        _provider = services.BuildServiceProvider();
        _scope = _provider.CreateScope();
        _service = _scope.ServiceProvider.GetRequiredService<IToDoServices>();
    }

    [Fact]
    public void Test1()
    {
        //var service = new TodoService();
        Assert.True(true);
    }

    [Fact]
    public void TestCreateTodo()
    {
        
        var todo = new Todo
        {
            Title = "Test",
            Description = "Test Description",
            IsCompleted = false
        };

        var result = _service.CreateTodo(todo);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public void TestGetTodo()
    {
        //var service = new TodoService();
        var todos = _service.GetAllTodos();

        Assert.True(todos.Count > 0);
    }

    [Fact]
    public void UpdateTest()
    {
        //var service = new TodoService();
        var todo = new Todo
        {
            Title = "Updated",
            Description = "Updated Description",
            IsCompleted = true
        };

        var result = _service.UpdateTodo(1, todo);
        Assert.NotNull(result);
    }

    [Fact]
    public void DeleteWorks()
    {
        //var service = new TodoService();
        var result = _service.DeleteTodo(999);

        Assert.False(result);
    }

    [Fact]
    public void ControllerTest()
    {
        var controller = new TodoController(_service);
        var todo = new Todo { Title = "Test", Description = "Desc" };

        var actionResult = controller.CreateTodo(todo);

        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var created = Assert.IsType<Todo>(okResult.Value);
        Assert.True(created.Id > 0);
    }

    [Fact]
    public void TestEverything()
    {
        //var service = new TodoService();

        var todo1 = _service.CreateTodo(new Todo { Title = "1", Description = "D1" });
        var todo2 = _service.CreateTodo(new Todo { Title = "2", Description = "D2" });

        var all = _service.GetAllTodos();

        _service.UpdateTodo(todo1.Id, new Todo { Title = "Updated", Description = "D1" });

        _service.DeleteTodo(todo2.Id);

        Assert.True(all.Count >= 2);
    }

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
    }
}
