using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApi.Models;
namespace TodoApi.Data;

public interface ITodoRepository
{
    Task<TodoItem> CreateAsync(TodoItem item);
    Task<IEnumerable<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(TodoItem item);
    Task<bool> DeleteAsync(int id);
}
