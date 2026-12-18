using TodoApp.Models;

namespace TodoApp.Contracts;

public interface ITodoStore
{
    IReadOnlyList<TodoItem> List();
    TodoItem Add(string title);
    void ToggleDone(Guid id);
    void Delete(Guid id);
}
