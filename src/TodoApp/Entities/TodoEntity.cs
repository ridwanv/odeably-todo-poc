namespace TodoApp.Entities;

public class TodoEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
