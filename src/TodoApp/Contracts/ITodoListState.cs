using TodoApp.Models;

namespace TodoApp.Contracts;

public interface ITodoListState
{
    IReadOnlyList<TodoItem> Items { get; }
    void DeleteItem(int id);
}
