using Bunit;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Components.Pages;
using TodoApp.Contracts;
using TodoApp.Services;

namespace TodoApp.Tests;

public class FilterTodoTests : TestContext
{
    private readonly SqliteConnection _connection;
    private readonly TodoDbContext _dbContext;

    public FilterTodoTests()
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
    public void Filter_All_ShowsAllItems()
    {
        var store = CreateStore();
        store.Add("Active item");
        var done = store.Add("Done item");
        store.ToggleDone(done.Id);
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        var items = cut.FindAll("li");

        Assert.Equal(2, items.Count);
    }

    [Fact]
    public void Filter_Active_ShowsOnlyActiveItems()
    {
        var store = CreateStore();
        store.Add("Active item");
        var done = store.Add("Done item");
        store.ToggleDone(done.Id);
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        cut.FindAll("button").First(b => b.TextContent == "Active").Click();

        var items = cut.FindAll("li");
        Assert.Single(items);
        Assert.Contains("Active item", items[0].TextContent);
    }

    [Fact]
    public void Filter_Done_ShowsOnlyDoneItems()
    {
        var store = CreateStore();
        store.Add("Active item");
        var done = store.Add("Done item");
        store.ToggleDone(done.Id);
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        cut.FindAll("button").First(b => b.TextContent == "Done").Click();

        var items = cut.FindAll("li");
        Assert.Single(items);
        Assert.Contains("Done item", items[0].TextContent);
    }

    [Fact]
    public void Filter_All_IsSelectedByDefault()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        var allButton = cut.FindAll("button").First(b => b.TextContent == "All");

        Assert.Contains("selected", allButton.ClassList);
    }

    [Fact]
    public void Filter_Active_MarksButtonAsSelected()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.FindAll("button").First(b => b.TextContent == "Active").Click();

        var activeButton = cut.FindAll("button").First(b => b.TextContent == "Active");
        Assert.Contains("selected", activeButton.ClassList);
    }

    [Fact]
    public void Filter_Done_MarksButtonAsSelected()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.FindAll("button").First(b => b.TextContent == "Done").Click();

        var doneButton = cut.FindAll("button").First(b => b.TextContent == "Done");
        Assert.Contains("selected", doneButton.ClassList);
    }

    [Fact]
    public void ItemCount_SingleActiveItem_ReadsSingular()
    {
        var store = CreateStore();
        store.Add("Single item");
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        Assert.Contains("1 item left", cut.Markup);
    }

    [Fact]
    public void ItemCount_MultipleActiveItems_ReadsPlural()
    {
        var store = CreateStore();
        store.Add("Item one");
        store.Add("Item two");
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        Assert.Contains("2 items left", cut.Markup);
    }

    [Fact]
    public void ClearDone_RemovesAllDoneItems()
    {
        var store = CreateStore();
        store.Add("Active item");
        var done = store.Add("Done item");
        store.ToggleDone(done.Id);
        Services.AddSingleton<ITodoStore>(store);
        var cut = RenderComponent<Home>();

        cut.FindAll("button").First(b => b.TextContent == "Clear done").Click();

        var items = cut.FindAll("li");
        Assert.Single(items);
        Assert.Contains("Active item", items[0].TextContent);
    }
}
