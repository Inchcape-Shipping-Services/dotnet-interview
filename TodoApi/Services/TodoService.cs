using TodoApi.DTOs;
using TodoApi.Exceptions;
using TodoApi.Interfaces;
using TodoApi.Mapping;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;
    private readonly ILogger<TodoService> _logger;

    public TodoService(
        ITodoRepository todoRepository,
        ILogger<TodoService> logger)
    {
        _todoRepository = todoRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<TodoResponse>> GetAllAsync()
    {
        _logger.LogInformation("Getting all TODO items.");

        var todos = await _todoRepository.GetAllAsync();

        return todos.Select(x => x.ToResponse());
    }

    public async Task<TodoResponse> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Getting TODO item with id {TodoId}.",
            id);

        var todo = await _todoRepository.GetByIdAsync(id);

        if (todo is null)
        {
            _logger.LogWarning(
                "TODO item with id {TodoId} was not found.",
                id);

            throw new TodoNotFoundException(id);
        }

        return todo.ToResponse();
    }

    public async Task<TodoResponse> CreateAsync(
        CreateTodoRequest request)
    {
        _logger.LogInformation(
            "Creating TODO item with title {Title}.",
            request.Title);

        var todo = request.ToEntity();

        var createdTodo =
            await _todoRepository.AddAsync(todo);

        return createdTodo.ToResponse();
    }

    public async Task<TodoResponse> UpdateAsync(
        int id,
        UpdateTodoRequest request)
    {
        _logger.LogInformation(
            "Updating TODO item with id {TodoId}.",
            id);

        var todo = await _todoRepository.GetByIdAsync(id);

        if (todo is null)
        {
            _logger.LogWarning(
                "Cannot update TODO item with id {TodoId}.",
                id);

            throw new TodoNotFoundException(id);
        }

        request.UpdateEntity(todo);

        await _todoRepository.UpdateAsync(todo);

        return todo.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation(
            "Deleting TODO item with id {TodoId}.",
            id);

        var todo = await _todoRepository.GetByIdAsync(id);

        if (todo is null)
        {
            _logger.LogWarning(
                "Cannot delete TODO item with id {TodoId}.",
                id);

            throw new TodoNotFoundException(id);
        }

        await _todoRepository.DeleteAsync(todo);

        _logger.LogInformation(
            "TODO item with id {TodoId} deleted.",
            id);
    }
}