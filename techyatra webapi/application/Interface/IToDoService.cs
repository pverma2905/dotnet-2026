using Crud.Model;

namespace Crud.Interface
{
    public interface IToDoService
    {
        Todo CreateTodo(Todo todo);
        List<Todo> GetAllTodos();
        Todo GetTodoById(int id);
        Todo UpdateTodo(Todo todo);
        bool DeleteTodo(int id);
    }
}
