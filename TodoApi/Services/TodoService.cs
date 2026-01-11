using TodoApi.DTOs;
using TodoApi.Exceptions;
using TodoApi.Mappers;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoService(ITodoRepository repository, ITodoMapper mapper) : ITodoService
{
    public async Task<TodoResponse> CreateAsync(CreateTodoRequest request)
    {
        var todo = mapper.ToDomain(request);
        var createdTodo = await repository.CreateAsync(todo);
        return mapper.ToResponse(createdTodo);
    }

    public async Task<List<TodoResponse>> GetAllAsync()
    {
        var todos = await repository.GetAllAsync();
        return mapper.ToResponseList(todos);
    }

    public async Task<TodoResponse?> GetByIdAsync(int id)
    {
        var todo = await repository.GetByIdAsync(id);
        return todo == null ? null : mapper.ToResponse(todo);
    }

    public async Task<TodoResponse> UpdateAsync(int id, UpdateTodoRequest request)
    {
        var existingTodo = await repository.GetByIdAsync(id) ?? throw new TodoNotFoundException(id);
        var todo = mapper.ToDomain(request);
        var updatedTodo = await repository.UpdateAsync(id, todo);
        updatedTodo.CreatedAt = existingTodo.CreatedAt;
        return mapper.ToResponse(updatedTodo);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingTodo = await repository.GetByIdAsync(id);
        if (existingTodo == null)
        {
            return false;
        }

        return await repository.DeleteAsync(id);
    }
}