using TodoApi.Models.Entities;

namespace TodoApi.Repositories
{
    public interface ITodoRepository
    {
        Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken);
        Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken);
        Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Todo todo, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    }
}
