using Microsoft.Extensions.Logging;
using NUnit.Framework;
using TodoApi.Models.Entities;
using TodoApi.Repositories;
using TodoApi.Services;

namespace TodoApi.Tests;

[TestFixture]
public class TodoServiceTests
{
    private TodoService _service = null!;
    private FakeTodoRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new FakeTodoRepository();
        _service = new TodoService(_repository, CreateLogger<TodoService>());
    }

    [Test]
    public async Task CreateTodoAsync_WithValidTitle_CreatesTodo()
    {
        var todo = new Todo
        {
            Title = "Buy milk",
            Description = "2 liters",
            IsCompleted = false
        };

        var result = await _service.CreateTodoAsync(todo, CancellationToken.None);

        Assert.That(result.Id, Is.EqualTo(1));
        Assert.That(result.Title, Is.EqualTo("Buy milk"));
        Assert.That(_repository.StoredTodos, Has.Count.EqualTo(1));
    }

    [Test]
    public void CreateTodoAsync_WithEmptyTitle_ThrowsArgumentException()
    {
        var todo = new Todo
        {
            Title = "",
            Description = "Invalid"
        };

        var exception = Assert.ThrowsAsync<ArgumentException>(async () =>
            await _service.CreateTodoAsync(todo, CancellationToken.None));

        Assert.That(exception!.Message, Is.EqualTo("Title is required."));
    }

    [Test]
    public async Task GetAllTodosAsync_ReturnsRepositoryData()
    {
        _repository.StoredTodos.Add(new Todo { Id = 1, Title = "A" });
        _repository.StoredTodos.Add(new Todo { Id = 2, Title = "B" });

        var result = await _service.GetAllTodosAsync(CancellationToken.None);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public void UpdateTodoAsync_WithInvalidId_ThrowsArgumentException()
    {
        var todo = new Todo
        {
            Id = 0,
            Title = "Updated"
        };

        var exception = Assert.ThrowsAsync<ArgumentException>(async () =>
            await _service.UpdateTodoAsync(todo, CancellationToken.None));

        Assert.That(exception!.Message, Is.EqualTo("A valid todo id is required."));
    }

    [Test]
    public async Task DeleteTodoAsync_DelegatesToRepository()
    {
        _repository.DeleteResult = true;

        var result = await _service.DeleteTodoAsync(5, CancellationToken.None);

        Assert.That(result, Is.True);
        Assert.That(_repository.LastDeletedId, Is.EqualTo(5));
    }

    private static ILogger<T> CreateLogger<T>()
    {
        return LoggerFactory.Create(builder => { }).CreateLogger<T>();
    }

    private sealed class FakeTodoRepository : ITodoRepository
    {
        public List<Todo> StoredTodos { get; } = new();
        public bool DeleteResult { get; set; }
        public int LastDeletedId { get; private set; }

        public Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken)
        {
            todo.Id = StoredTodos.Count + 1;
            StoredTodos.Add(todo);
            return Task.FromResult(todo);
        }

        public Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Todo>>(StoredTodos);
        }

        public Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return Task.FromResult(StoredTodos.FirstOrDefault(x => x.Id == id));
        }

        public Task<bool> UpdateAsync(Todo todo, CancellationToken cancellationToken)
        {
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            LastDeletedId = id;
            return Task.FromResult(DeleteResult);
        }
    }
}
