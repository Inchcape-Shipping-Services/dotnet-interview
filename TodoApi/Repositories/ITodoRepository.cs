using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Repositories
{
    public interface ITodoRepository
    {
        Task<Todo?> CreateAsync(CreateTodoRequestDto todoinputDto);
        Task<bool> DeleteAsync(int id);
        Task<List<Todo>> GetAllAsync();
        Task<Todo?> GetByIdAsync(int id);
        Task<Todo?> UpdateAsync(int id, UpdateTodoRequestDto requestdto);
    }
}