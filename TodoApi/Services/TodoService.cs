using TodoApi.Models.Entities;
using TodoApi.Repositories;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;
        private readonly ILogger<TodoService> _logger;

        public TodoService(ITodoRepository todoRepository, ILogger<TodoService> logger)
        {
            _todoRepository = todoRepository;
            _logger = logger;
        }

        public async Task<Todo> CreateTodoAsync(Todo todo, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
            {
                throw new ArgumentException("Title is required.");
            }

            _logger.LogInformation("Creating todo with title: {Title}", todo.Title);
            return await _todoRepository.CreateAsync(todo, cancellationToken);
        }

        public async Task<IReadOnlyList<Todo>> GetAllTodosAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching all todos");
            return await _todoRepository.GetAllAsync(cancellationToken);
        }

        public async Task<Todo?> GetTodoByIdAsync(int id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching todo by id: {TodoId}", id);
            return await _todoRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<bool> UpdateTodoAsync(Todo todo, CancellationToken cancellationToken)
        {
            if (todo.Id <= 0)
            {
                throw new ArgumentException("A valid todo id is required.");
            }

            _logger.LogInformation("Updating todo id: {TodoId}", todo.Id);
            return await _todoRepository.UpdateAsync(todo, cancellationToken);
        }

        public async Task<bool> DeleteTodoAsync(int id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting todo id: {TodoId}", id);
            return await _todoRepository.DeleteAsync(id, cancellationToken);
        }
    }
}
