using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.Contracts;
using TodoApp.Services;

namespace TodoApp.Tests;

public class TodoStoreTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TodoDbContext _dbContext;

    public TodoStoreTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _dbContext = new TodoDbContext(
            new DbContextOptionsBuilder<TodoDbContext>()
                .UseSqlite(_connection)
                .Options);
        _dbContext.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    private ITodoStore CreateStore() => new TodoStore(_dbContext);

    [Fact]
    public void Add_ValidTitle_ReturnsItemWithTrimmedTitle()
    {
        var store = CreateStore();

        var item = store.Add("  Buy milk  ");

        Assert.Equal("Buy milk", item.Title);
        Assert.False(item.IsDone);
        Assert.NotEqual(Guid.Empty, item.Id);
    }

    [Fact]
    public void Add_ValidTitle_ItemAppearsInList()
    {
        var store = CreateStore();

        var item = store.Add("Write tests");
        var list = store.List();

        Assert.Contains(list, i => i.Id == item.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Add_EmptyOrWhitespaceTitle_ThrowsArgumentException(string title)
    {
        var store = CreateStore();

        Assert.Throws<ArgumentException>(() => store.Add(title));
    }

    [Fact]
    public void List_MultipleItems_ReturnsOldestFirst()
    {
        var store = CreateStore();

        var first = store.Add("First task");
        // small delay to ensure distinct CreatedAt values
        System.Threading.Thread.Sleep(5);
        var second = store.Add("Second task");
        System.Threading.Thread.Sleep(5);
        var third = store.Add("Third task");

        var list = store.List();

        Assert.Equal(first.Id, list[0].Id);
        Assert.Equal(second.Id, list[1].Id);
        Assert.Equal(third.Id, list[2].Id);
    }

    [Fact]
    public void ToggleDone_ExistingItem_FlipsDoneFlag()
    {
        var store = CreateStore();
        var item = store.Add("Toggle me");
        Assert.False(item.IsDone);

        store.ToggleDone(item.Id);
        var afterToggle = store.List().Single(i => i.Id == item.Id);
        Assert.True(afterToggle.IsDone);

        store.ToggleDone(item.Id);
        var afterSecondToggle = store.List().Single(i => i.Id == item.Id);
        Assert.False(afterSecondToggle.IsDone);
    }

    [Fact]
    public void Delete_ExistingItem_RemovesItFromList()
    {
        var store = CreateStore();
        var item = store.Add("Delete me");

        store.Delete(item.Id);
        var list = store.List();

        Assert.DoesNotContain(list, i => i.Id == item.Id);
    }

    [Fact]
    public void Delete_NonExistentId_DoesNotThrow()
    {
        var store = CreateStore();

        var exception = Record.Exception(() => store.Delete(Guid.NewGuid()));

        Assert.Null(exception);
    }
}
