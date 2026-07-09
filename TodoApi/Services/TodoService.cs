using TodoApi.Data;
using TodoApi.Interfaces;
using TodoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace TodoApi.Services
{
    public class TodoService : IToDoServices
    {
        private readonly ToDoDbContext _db;

        public TodoService(ToDoDbContext db) => _db = db;

        public Todo CreateTodo(Todo todo)
        {
            todo.CreatedAt = DateTime.UtcNow;
            _db.Todos.Add(todo);
            _db.SaveChanges();

            return todo;
        }

        public List<Todo> GetAllTodos()
        {
           return _db.Todos.AsNoTracking().ToList();
        }

        public Todo GetTodoById(int id)
        {
          return _db.Todos.AsNoTracking().FirstOrDefault(t => t.Id == id);
        }

        public Todo UpdateTodo(int id, Todo todo)
        {
            var prev = _db.Todos.Find(id);
            if (prev == null) return null;
            prev.Title = todo.Title;
            prev.Description = todo.Description;
            prev.IsCompleted = todo.IsCompleted;
            _db.SaveChanges();
            return prev;
        }

        public bool DeleteTodo(int id)
        {
            var prev = _db.Todos.Find(id);
            if (prev == null) return false;
            _db.Todos.Remove(prev);
            _db.SaveChanges();
            return true;
        }
    }
}
