using TodoApp.Contracts;
using TodoApp.Entities;
using TodoApp.Models;

namespace TodoApp.Services;

public sealed class TodoStore(TodoDbContext dbContext) : ITodoStore
{
    public IReadOnlyList<TodoItem> List()
    {
        return [.. dbContext.Todos
            .ToList()
            .OrderBy(e => e.CreatedAt)
            .Select(ToItem)];
    }

    public TodoItem Add(string title)
    {
        var trimmed = title.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw new ArgumentException("Title must not be empty or whitespace.", nameof(title));
        }

        var entity = new TodoEntity
        {
            Id = Guid.NewGuid(),
            Title = trimmed,
            IsDone = false,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        dbContext.Todos.Add(entity);
        dbContext.SaveChanges();

        return ToItem(entity);
    }

    public void ToggleDone(Guid id)
    {
        var entity = dbContext.Todos.Find(id);
        if (entity is null)
        {
            return;
        }

        entity.IsDone = !entity.IsDone;
        dbContext.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var entity = dbContext.Todos.Find(id);
        if (entity is null)
        {
            return;
        }

        dbContext.Todos.Remove(entity);
        dbContext.SaveChanges();
    }

    private static TodoItem ToItem(TodoEntity entity) =>
        new()
        {
            Id = entity.Id,
            Title = entity.Title,
            IsDone = entity.IsDone,
            CreatedAt = entity.CreatedAt,
        };
}
