using TodoApi.Dtos;

namespace TodoApi.Services
{
    /// <summary>
    /// Business logic for TODO items. Operates on DTOs so the API contract is
    /// decoupled from the persistence entity.
    /// </summary>
    public interface ITodoService
    {
        Task<TodoResponse> CreateTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);

        Task<List<TodoResponse>> GetAllTodosAsync(CancellationToken cancellationToken = default);

        /// <summary>Throws TodoNotFoundException if no item with this id exists.</summary>
        Task<TodoResponse> GetTodoByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>Throws TodoNotFoundException if no item with this id exists.</summary>
        Task<TodoResponse> UpdateTodoAsync(int id, UpdateTodoRequest request, CancellationToken cancellationToken = default);

        /// <summary>Throws TodoNotFoundException if no item with this id exists.</summary>
        Task DeleteTodoAsync(int id, CancellationToken cancellationToken = default);
    }
}
