using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Mappers;

public interface ITodoMapper
{
    Todo ToDomain(CreateTodoRequest request);

    Todo ToDomain(UpdateTodoRequest request);

    TodoResponse ToResponse(Todo todo);

    List<TodoResponse> ToResponseList(List<Todo> todos);
}