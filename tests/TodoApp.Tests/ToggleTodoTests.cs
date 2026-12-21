using Bunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Components.Pages;
using TodoApp.Contracts;
using TodoApp.Services;

namespace TodoApp.Tests;

public class ToggleTodoTests : TestContext
{
    private readonly SqliteConnection _connection;
    private readonly TodoDbContext _dbContext;

    public ToggleTodoTests()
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
    public void ToggleItem_CheckingCheckbox_AddsDoneClass()
    {
        var store = CreateStore();
        store.Add("Test item");
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        cut.Find("input[type=checkbox]").Change(true);

        Assert.Contains("done", cut.Find("li").ClassList);
    }

    [Fact]
    public void ToggleItem_UncheckingCheckbox_RemovesDoneClass()
    {
        var store = CreateStore();
        var item = store.Add("Test item");
        store.ToggleDone(item.Id);
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        cut.Find("input[type=checkbox]").Change(false);

        Assert.DoesNotContain("done", cut.Find("li").ClassList);
    }
}
