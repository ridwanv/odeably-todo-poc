using Bunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Components.Pages;
using TodoApp.Contracts;
using TodoApp.Services;

namespace TodoApp.Tests;

public class DeleteTodoTests : TestContext
{
    private readonly SqliteConnection _connection;
    private readonly TodoDbContext _dbContext;

    public DeleteTodoTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _dbContext = new TodoDbContext(
            new DbContextOptionsBuilder<TodoDbContext>()
                .UseSqlite(_connection)
                .Options);
        _dbContext.Database.EnsureCreated();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _dbContext.Dispose();
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }

    private ITodoStore CreateStore() => new TodoStore(_dbContext);

    [Fact]
    public void DeleteItem_OneOfSeveral_RemovesOnlyThatItem()
    {
        var store = CreateStore();
        store.Add("Keep me");
        var target = store.Add("Delete me");
        store.Add("Also keep me");
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        cut.FindAll("button")
            .First(b => b.GetAttribute("aria-label") == $"Delete '{target.Title}'")
            .Click();

        var items = cut.FindAll("li");
        Assert.Equal(2, items.Count);
        Assert.DoesNotContain(items, li => li.TextContent.Contains("Delete me"));
    }

    [Fact]
    public void DeleteButton_HasAccessibleLabelNamingItem()
    {
        var store = CreateStore();
        store.Add("My task");
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        var deleteButton = cut.FindAll("button")
            .FirstOrDefault(b => b.GetAttribute("aria-label") == "Delete 'My task'");

        Assert.NotNull(deleteButton);
    }
}
