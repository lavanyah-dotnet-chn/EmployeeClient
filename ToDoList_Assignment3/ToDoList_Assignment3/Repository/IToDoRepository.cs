using ToDoList_Assignment3.Models;
namespace ToDoList_Assignment3.Repositories
{
    public interface IToDoRepository
    {
        Task<IEnumerable<ToDoTask>> GetAllAsync();
        Task<ToDoTask> GetByIdAsync(int id);
        Task AddAsync(ToDoTask task);
        Task UpdateAsync(ToDoTask task);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
