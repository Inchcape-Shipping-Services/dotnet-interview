using TodoApi.Models;

namespace TodoApi.Interfaces
{
    public interface ITodoService
    {
        Task<bool> CreateTodo(Todo todo);
        Task<Todo?> GetTodoById(int id);
        Task<IEnumerable<Todo>> GetAllTodos();
        Task<bool> UpdateTodo(int id, Todo request);
        Task<bool> DeleteTodo(int id);
    }
}