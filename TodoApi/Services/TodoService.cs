using Microsoft.Data.Sqlite;
using TodoApi.Controllers;
using TodoApi.Dtos;
using TodoApi.Extensions;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repository;
        private readonly ILogger<TodoService> _logger;
        public TodoService(ITodoRepository todoRepository, ILogger<TodoService> logger)
        {
            _repository = todoRepository;
            _logger=logger;

        }

        public async Task<TodoOutputDto?> CreateAsync(CreateTodoRequestDto todoinputDto)
        {
            _logger.LogInformation("Creating a new todo with title: {Title}", todoinputDto.Title);
            var todo = await _repository.CreateAsync(todoinputDto);
            if (todo == null)
            {
                return null;
            }
            _logger.LogInformation("Todo created successfully.");
            return todo.ToDto();
        }

        public async Task<List<TodoOutputDto>> GetAllAsync()
        {
            var todos = await _repository.GetAllAsync();

            _logger.LogInformation("Retrieved {Count} todos from database",todos.Count);
            var todoOutputDto = todos.Select(x => x.ToDto()).ToList();

            return todoOutputDto;
        }


        public async Task<TodoOutputDto?> GetByIdAsync(int id)
        {
            var todo = await _repository.GetByIdAsync(id);
            if (todo == null)
            {
                _logger.LogWarning("Todo with Id {Id} was not found.", id);
                return null;
            }

            return todo.ToDto();
        }

        public async Task<TodoOutputDto?> UpdateAsync(int id, UpdateTodoRequestDto requestdto)
        {
            _logger.LogInformation("update todo with title: {Title}", requestdto.Title);
            var existingTodo = await GetByIdAsync(id);
            if (existingTodo == null)
            {
                _logger.LogWarning("Cannot update. Todo not found with Id {TodoId}", id);
                throw new KeyNotFoundException("Todo for update is not found");
            }
            var todo = await _repository.UpdateAsync(id, requestdto);
            if (todo == null)
            {
                _logger.LogWarning("Todo with Id {Id} was not found.", id);
                return null;
            }

            return todo.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("deleting todo with id: {Id}", id);
            return await _repository.DeleteAsync(id);
        }

    }
}
