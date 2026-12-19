using TodoApi.Controllers;
using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Services
{
    public interface ITodoService
    {
        Task<TodoOutputDto?> CreateAsync(CreateTodoRequestDto todoinputDto);
        Task<List<TodoOutputDto>> GetAllAsync();
        Task<TodoOutputDto?> GetByIdAsync(int id);
        Task<TodoOutputDto?> UpdateAsync(int id, UpdateTodoRequestDto requestdto);
        Task<bool> DeleteAsync(int id);
    }
}