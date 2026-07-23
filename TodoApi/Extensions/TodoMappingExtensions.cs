using TodoApi.Dtos;
using TodoApi.Models;

namespace TodoApi.Extensions
{
    public static class TodoMappingExtensions
    {
        public static TodoOutputDto ToDto(this Todo todo)
        {
            return new TodoOutputDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt
            };
        }
    }
}
