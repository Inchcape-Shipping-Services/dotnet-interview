using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<TodoResponse> CreateAsync(CreateTodoRequest request);

    Task<List<TodoResponse>> GetAllAsync();

    Task<TodoResponse?> GetByIdAsync(int id);

    Task<TodoResponse> UpdateAsync(int id, UpdateTodoRequest request);

    Task<bool> DeleteAsync(int id);
}