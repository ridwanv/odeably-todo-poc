using TodoApp.Contracts;
using TodoApp.Models;

namespace TodoApp.Services;

public sealed class TodoListState : ITodoListState
{
    private readonly List<TodoItem> _items =
    [
        new TodoItem(1, "Buy groceries"),
        new TodoItem(2, "Walk the dog"),
        new TodoItem(3, "Read a book"),
    ];

    public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

    public void DeleteItem(int id) =>
        _items.RemoveAll(i => i.Id == id);
}
