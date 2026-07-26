using TodoApi.Models.Entities;

namespace TodoApi.Services
{
    public interface ITodoService
    {
        Task<Todo> CreateTodoAsync(Todo todo, CancellationToken cancellationToken);
        Task<IReadOnlyList<Todo>> GetAllTodosAsync(CancellationToken cancellationToken);
        Task<Todo?> GetTodoByIdAsync(int id, CancellationToken cancellationToken);
        Task<bool> UpdateTodoAsync(Todo todo, CancellationToken cancellationToken);
        Task<bool> DeleteTodoAsync(int id, CancellationToken cancellationToken);
    }
}
