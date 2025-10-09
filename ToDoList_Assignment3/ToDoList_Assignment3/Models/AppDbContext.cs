using Microsoft.EntityFrameworkCore;
using ToDoList_Assignment3.Models;

namespace ToDoList_Assignment3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<ToDoTask> ToDoTasks { get; set; }
    }
}
