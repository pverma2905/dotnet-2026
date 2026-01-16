using Crud.Context;
using Crud.Interface;
using Crud.Model;
using Microsoft.EntityFrameworkCore;

namespace Crud.Service
{
    public class TodoService : IToDoService
    {
        private readonly ToDoContext _toDoContext;
        public TodoService(ToDoContext toDoContext)
        {
            _toDoContext = toDoContext;
        }
        public Todo CreateTodo(Todo todo)
        {
            var result = _toDoContext.ToDos.Add(todo);
            _toDoContext.SaveChanges();
            return result.Entity;
        }

        public bool DeleteTodo(int id)
        {
            var result = _toDoContext.ToDos.SingleOrDefault(t => t.Id == id);
            if (result == null)
            {
                throw new Exception("Todo not found");
            }
            try
            {
                _toDoContext.Remove(result);
                _toDoContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Todo> GetAllTodos()
        {
            var todos = _toDoContext.ToDos.ToList();
            return todos;
        }

        public Todo GetTodoById(int id)
        {
            var todo = _toDoContext.ToDos.SingleOrDefault(t => t.Id == id);
            return todo;
        }

        public Todo UpdateTodo(Todo todo)
        {
            var result = _toDoContext.ToDos.AsNoTracking().SingleOrDefault(t => t.Id == todo.Id);
            if (result == null)
            {
                throw new Exception("Update the valid data");
            }
            var updatedData = _toDoContext.Update(todo);
            _toDoContext.SaveChanges();
            return updatedData.Entity;
        }
        
    }
}
