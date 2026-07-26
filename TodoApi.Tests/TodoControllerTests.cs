using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using TodoApi.Controllers;
using TodoApi.Models.Entities;
using TodoApi.Models.Requests;
using TodoApi.Services;

namespace TodoApi.Tests;

[TestFixture]
public class TodoControllerTests
{
    private TodoController _controller = null!;
    private FakeTodoService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new FakeTodoService();
        _controller = new TodoController(_service, CreateLogger<TodoController>());
    }

    [Test]
    public async Task CreateTodo_ReturnsCreatedAtActionWithCreatedTodo()
    {
        var request = new CreateTodoRequest
        {
            Title = "Read book",
            Description = "Chapter 1",
            IsCompleted = false
        };

        var result = await _controller.CreateTodo(request, CancellationToken.None);

        Assert.That(result, Is.TypeOf<CreatedAtActionResult>());

        var createdResult = (CreatedAtActionResult)result;
        var todo = (Todo)createdResult.Value!;

        Assert.That(createdResult.ActionName, Is.EqualTo(nameof(TodoController.GetTodoById)));
        Assert.That(todo.Id, Is.EqualTo(10));
        Assert.That(todo.Title, Is.EqualTo("Read book"));
    }

    [Test]
    public async Task GetTodoById_WhenTodoExists_ReturnsOk()
    {
        _service.TodoById = new Todo { Id = 4, Title = "Existing" };

        var result = await _controller.GetTodoById(4, CancellationToken.None);

        Assert.That(result, Is.TypeOf<OkObjectResult>());
    }

    [Test]
    public async Task GetTodoById_WhenTodoDoesNotExist_ReturnsNotFound()
    {
        _service.TodoById = null;

        var result = await _controller.GetTodoById(999, CancellationToken.None);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task UpdateTodo_WhenTodoDoesNotExist_ReturnsNotFound()
    {
        _service.TodoById = null;

        var result = await _controller.UpdateTodo(3, new UpdateTodoRequest { Title = "Updated" }, CancellationToken.None);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task DeleteTodo_WhenDeleteSucceeds_ReturnsNoContent()
    {
        _service.DeleteResult = true;

        var result = await _controller.DeleteTodo(6, CancellationToken.None);

        Assert.That(result, Is.TypeOf<NoContentResult>());
    }

    [Test]
    public async Task DeleteTodo_WhenDeleteFails_ReturnsNotFound()
    {
        _service.DeleteResult = false;

        var result = await _controller.DeleteTodo(6, CancellationToken.None);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    private static ILogger<T> CreateLogger<T>()
    {
        return LoggerFactory.Create(builder => { }).CreateLogger<T>();
    }

    private sealed class FakeTodoService : ITodoService
    {
        public Todo? TodoById { get; set; }
        public bool DeleteResult { get; set; }

        public Task<Todo> CreateTodoAsync(Todo todo, CancellationToken cancellationToken)
        {
            todo.Id = 10;
            return Task.FromResult(todo);
        }

        public Task<IReadOnlyList<Todo>> GetAllTodosAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Todo>>(new List<Todo>());
        }

        public Task<Todo?> GetTodoByIdAsync(int id, CancellationToken cancellationToken)
        {
            return Task.FromResult(TodoById);
        }

        public Task<bool> UpdateTodoAsync(Todo todo, CancellationToken cancellationToken)
        {
            return Task.FromResult(true);
        }

        public Task<bool> DeleteTodoAsync(int id, CancellationToken cancellationToken)
        {
            return Task.FromResult(DeleteResult);
        }
    }
}
