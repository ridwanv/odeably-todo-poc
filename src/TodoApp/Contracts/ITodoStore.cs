using TodoApp.Models;

namespace TodoApp.Contracts;

public interface ITodoStore
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync();
    Task<TodoItem> AddAsync(string title);
    Task SetCompleteAsync(int id, bool isComplete);
    Task DeleteAsync(int id);
}
