using TodoApi.Models.Entities;
using TodoApi.Models.Requests;

namespace TodoApi.Mappers
{
    public static class TodoMapper
    {
        public static Todo ToEntity(this CreateTodoRequest request)
        {
            return new Todo
            {
                Title = request.Title,
                Description = request.Description,
                IsCompleted = request.IsCompleted
            };
        }

        public static Todo ToEntity(this UpdateTodoRequest request, int id, DateTime createdAt)
        {
            return new Todo
            {
                Id = id,
                Title = request.Title,
                Description = request.Description,
                IsCompleted = request.IsCompleted,
                CreatedAt = createdAt
            };
        }
    }
}
