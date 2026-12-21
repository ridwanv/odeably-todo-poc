using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TodoApp.Components.Pages;
using TodoApp.Contracts;
using TodoApp.Services;

namespace TodoApp.Tests;

public class AddTodoTests : TestContext
{
    private readonly SqliteConnection _connection;
    private readonly TodoDbContext _dbContext;

    public AddTodoTests()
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
    public void AddItem_ValidTitle_AppearsAtBottomOfList()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.Find("input").Input("Buy milk");
        cut.Find("button").Click();

        var items = cut.FindAll("li");
        Assert.Single(items);
        Assert.Contains("Buy milk", items[0].TextContent);
    }

    [Fact]
    public void AddItem_ValidTitle_ClearsInputBox()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.Find("input").Input("Buy milk");
        cut.Find("button").Click();

        Assert.Equal(string.Empty, cut.Find("input").GetAttribute("value") ?? string.Empty);
    }

    [Fact]
    public void AddItem_EmptyTitle_ShowsValidationMessage()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.Find("button").Click();

        Assert.Contains("cannot be empty", cut.Find(".validation-message").TextContent);
    }

    [Fact]
    public void AddItem_EmptyTitle_DoesNotAddToList()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.Find("button").Click();

        Assert.Empty(cut.FindAll("li"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddItem_EmptyOrWhitespaceTitle_ShowsValidationMessage(string title)
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.Find("input").Input(title);
        cut.Find("button").Click();

        Assert.Contains("cannot be empty", cut.Find(".validation-message").TextContent);
        Assert.Empty(cut.FindAll("li"));
    }

    [Fact]
    public async Task HandleKeyDown_EnterKey_AddsItem()
    {
        Services.AddSingleton<ITodoStore>(CreateStore());
        var cut = RenderComponent<Home>();

        cut.Find("input").Input("Task via Enter");
        await cut.Find("input").TriggerEventAsync(
            "onkeydown",
            new KeyboardEventArgs { Key = "Enter" });

        var items = cut.FindAll("li");
        Assert.Single(items);
        Assert.Contains("Task via Enter", items[0].TextContent);
    }
}
