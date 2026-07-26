using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models.Entities;

namespace TodoApi.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly TodoDbContext _dbContext;
        private readonly ILogger<TodoRepository> _logger;

        public TodoRepository(TodoDbContext dbContext, ILogger<TodoRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken)
        {
            todo.CreatedAt = DateTime.UtcNow;

            await _dbContext.Todos.AddAsync(todo, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Todo created with id {TodoId}", todo.Id);
            return todo;
        }

        public async Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken)
        {
            var todos = await _dbContext.Todos
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Fetched {TodoCount} todos", todos.Count);
            return todos;
        }

        public async Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _dbContext.Todos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Todo todo, CancellationToken cancellationToken)
        {
            var existing = await _dbContext.Todos.FirstOrDefaultAsync(x => x.Id == todo.Id, cancellationToken);
            if (existing == null)
            {
                return false;
            }

            existing.Title = todo.Title;
            existing.Description = todo.Description;
            existing.IsCompleted = todo.IsCompleted;

            var rowsAffected = await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Updated todo id {TodoId}, rows affected {RowsAffected}", todo.Id, rowsAffected);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var existing = await _dbContext.Todos.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (existing == null)
            {
                return false;
            }

            _dbContext.Todos.Remove(existing);
            var rowsAffected = await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Deleted todo id {TodoId}, rows affected {RowsAffected}", id, rowsAffected);

            return rowsAffected > 0;
        }
    }
}
