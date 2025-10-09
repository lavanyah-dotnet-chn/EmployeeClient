using Microsoft.EntityFrameworkCore;
using ToDoList_Assignment3.Data;
using ToDoList_Assignment3.Models;
using ToDoList_Assignment3.Repositories;

namespace ToDoList_Assignment3.Repositories
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly AppDbContext _context;

        public ToDoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ToDoTask>> GetAllAsync() =>
            await _context.ToDoTasks.ToListAsync();

        public async Task<ToDoTask> GetByIdAsync(int id) =>
            await _context.ToDoTasks.FindAsync(id);

        public async Task AddAsync(ToDoTask task)
        {
            await _context.ToDoTasks.AddAsync(task);
        }

        public async Task UpdateAsync(ToDoTask task)
        {
            _context.Entry(task).State = EntityState.Modified;
        }

        public async Task DeleteAsync(int id)
        {
            var task = await _context.ToDoTasks.FindAsync(id);
            if (task != null) _context.ToDoTasks.Remove(task);
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();
    }
}
