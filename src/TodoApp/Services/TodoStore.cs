using TodoApp.Contracts;
using TodoApp.Models;

namespace TodoApp.Services;

public sealed class TodoStore : ITodoStore
{
    private readonly List<TodoItem> _items = [];
    private readonly Lock _lock = new();

    public IReadOnlyList<TodoItem> List()
    {
        lock (_lock)
        {
            return [.. _items.OrderBy(i => i.CreatedAt)];
        }
    }

    public TodoItem Add(string title)
    {
        var trimmed = title.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw new ArgumentException("Title must not be empty or whitespace.", nameof(title));
        }

        var item = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = trimmed,
            IsDone = false,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        lock (_lock)
        {
            _items.Add(item);
        }

        return item;
    }

    public void ToggleDone(Guid id)
    {
        lock (_lock)
        {
            var index = _items.FindIndex(i => i.Id == id);
            if (index < 0)
            {
                return;
            }

            _items[index] = _items[index] with { IsDone = !_items[index].IsDone };
        }
    }

    public void Delete(Guid id)
    {
        lock (_lock)
        {
            var index = _items.FindIndex(i => i.Id == id);
            if (index >= 0)
            {
                _items.RemoveAt(index);
            }
        }
    }
}
