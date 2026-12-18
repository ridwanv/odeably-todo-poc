namespace TodoApp.Models;

public sealed record TodoItem
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required bool IsDone { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
