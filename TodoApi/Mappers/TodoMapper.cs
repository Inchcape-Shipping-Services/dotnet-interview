using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Mappers;

public class TodoMapper : ITodoMapper
{
    public Todo ToDomain(CreateTodoRequest request)
    {
        return new Todo
        {
            Title = request.Title,
            Description = request.Description,
            IsCompleted = request.IsCompleted
        };
    }

    public Todo ToDomain(UpdateTodoRequest request)
    {
        return new Todo
        {
            Title = request.Title,
            Description = request.Description,
            IsCompleted = request.IsCompleted
        };
    }

    public TodoResponse ToResponse(Todo todo)
    {
        return new TodoResponse
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt
        };
    }

    public List<TodoResponse> ToResponseList(List<Todo> todos)
    {
        return [.. todos.Select(ToResponse)];
    }
}