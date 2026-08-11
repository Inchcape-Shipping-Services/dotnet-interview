using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Mapping;

public static class TodoMapper
{
    public static Todo ToEntity(
        this CreateTodoRequest request)
    {
        return new Todo
        {
            Title = request.Title.Trim(),
            IsCompleted = false
        };
    }

    public static TodoResponse ToResponse(
        this Todo todo)
    {
        return new TodoResponse
        {
            Id = todo.Id,
            Title = todo.Title,
            IsCompleted = todo.IsCompleted
        };
    }

    public static void UpdateEntity(
        this UpdateTodoRequest request,
        Todo todo)
    {
        todo.Title = request.Title.Trim();
        todo.IsCompleted = request.IsCompleted;
    }
}