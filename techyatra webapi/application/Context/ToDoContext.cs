using Crud.Model;
using Microsoft.EntityFrameworkCore;

namespace Crud.Context
{
    public class ToDoContext:DbContext
    {
        public ToDoContext(DbContextOptions<ToDoContext> options) : base(options)
        {
        }
        public DbSet<Todo> ToDos { get; set; }
        public DbSet<User> Users { get; set; }

    }
}
