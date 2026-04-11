using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using TodoApi.Controllers;
using TodoApi.Models;
using TodoApi.Services;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
namespace TodoApi.Tests;

public class UnitTest1
{

    private readonly ITodoService service;
    private readonly IConfiguration configuration;
    public UnitTest1()
    {
        // 1. Setup real configuration for Service Tests
        // We can point to a special "test" database so we don't ruin your real one
        var myConfiguration = new Dictionary<string, string> {
            {"ConnectionStrings:DefaultConnection", "Data Source=todos.db"}
        };

        configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(myConfiguration)
            .Build();

        service = new TodoService(configuration);
    }
    [Fact]
    public void Test1()
    {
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

        var result = service.CreateTodo(todo);

        Assert.NotNull(result);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public void TestGetTodo()
    {
        var todos = service.GetAllTodos();

        Assert.True(todos.Count > 0);
    }

    [Fact]
    public void UpdateTest()
    {
        var todo = new Todo
        {
            Title = "Updated",
            Description = "Updated Description",
            IsCompleted = true
        };

        var result = service.UpdateTodo(1, todo);
        Assert.NotNull(result);
    }

    [Fact]
    public void DeleteWorks()
    {
        var result = service.DeleteTodo(999);

        Assert.False(result);
    }

    [Fact]
    public void ControllerTest()
    {
        TodoController controller = new TodoController(service);
        var todo = new Todo { Title = "Test", Description = "Desc" };

        var result = controller.Create(todo);

        Assert.NotNull(result);
    }

    [Fact]
    public void TestEverything()
    {
        var todo1 = service.CreateTodo(new Todo { Title = "1", Description = "D1" });
        var todo2 = service.CreateTodo(new Todo { Title = "2", Description = "D2" });

        var all = service.GetAllTodos();

        service.UpdateTodo(todo1.Id, new Todo { Title = "Updated", Description = "D1" });

        service.DeleteTodo(todo2.Id);

        Assert.True(all.Count >= 2);
    }
}
