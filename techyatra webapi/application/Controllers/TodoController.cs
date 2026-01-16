using Crud.Interface;
using Crud.Model;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Crud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly IToDoService _service;
        //public ToDoController(IToDoService service)
        //{
        //    _service = service;
        //}

        public TodoController(IToDoService service)
        {
            _service = service;
        }

        // GET: api/<TodoController>
        [HttpGet]
        public List<Todo> Get()
        {
            var tasks = _service.GetAllTodos();
            return tasks;
        }

        // GET api/<TodoController>/5
        [HttpGet("{id}")]
        public Todo Get(int id)
        {
            var result = _service.GetTodoById(id);
            return result;
        }

        // POST api/<TodoController>
        [HttpPost]
        public Todo Post([FromBody] Todo todo)
        {
            var task = _service.CreateTodo(todo);
            return task;
        }

        // PUT api/<TodoController>/5
        [HttpPut("{id}")]
        public Todo Put(int id, [FromBody] Todo value)
        {
            if (id != value.Id)
            {
                throw new Exception("Please enter the valid details");
            }
            var result = _service.UpdateTodo(value);
            return result;
        }

        // DELETE api/<TodoController>/5
        [HttpDelete("{id}")]
        public bool Delete(int id)
        {
            bool result = _service.DeleteTodo(id);
            return result;
        }
    }
}
