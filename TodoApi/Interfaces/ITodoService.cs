using TodoApi.DTOs;

namespace TodoApi.Interfaces;

public interface ITodoService
{
    Task<IEnumerable<TodoResponse>> GetAllAsync();

    Task<TodoResponse> GetByIdAsync(int id);

    Task<TodoResponse> CreateAsync(CreateTodoRequest request);

    Task<TodoResponse> UpdateAsync(
        int id,
        UpdateTodoRequest request);

    Task DeleteAsync(int id);
}