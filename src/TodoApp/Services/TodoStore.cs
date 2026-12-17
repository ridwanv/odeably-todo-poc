using Microsoft.EntityFrameworkCore;
using TodoApp.Contracts;
using TodoApp.Models;

namespace TodoApp.Services;

public sealed class TodoStore(TodoDbContext dbContext) : ITodoStore
{
    public async Task<IReadOnlyList<TodoItem>> GetAllAsync() =>
        await dbContext.TodoItems.ToListAsync();

    public async Task<TodoItem> AddAsync(string title)
    {
        var item = new TodoItem { Title = title };
        dbContext.TodoItems.Add(item);
        await dbContext.SaveChangesAsync();
        return item;
    }

    public async Task SetCompleteAsync(int id, bool isComplete)
    {
        var item = await dbContext.TodoItems.FindAsync(id)
            ?? throw new KeyNotFoundException($"Todo item {id} not found.");
        item.IsComplete = isComplete;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await dbContext.TodoItems.FindAsync(id)
            ?? throw new KeyNotFoundException($"Todo item {id} not found.");
        dbContext.TodoItems.Remove(item);
        await dbContext.SaveChangesAsync();
    }
}
