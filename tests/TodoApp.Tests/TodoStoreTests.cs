using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.Services;

namespace TodoApp.Tests;

public sealed class TodoStoreTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TodoDbContext _dbContext;
    private readonly TodoStore _store;

    public TodoStoreTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new TodoDbContext(options);
        _dbContext.Database.EnsureCreated();

        _store = new TodoStore(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_WithTitle_ReturnsItemWithAssignedId()
    {
        var item = await _store.AddAsync("Buy groceries");

        Assert.True(item.Id > 0);
        Assert.Equal("Buy groceries", item.Title);
        Assert.False(item.IsComplete);
    }

    [Fact]
    public async Task GetAllAsync_AfterAddingItems_ReturnsAllItems()
    {
        await _store.AddAsync("Task one");
        await _store.AddAsync("Task two");

        var items = await _store.GetAllAsync();

        Assert.Equal(2, items.Count);
    }

    [Fact]
    public async Task SetCompleteAsync_ExistingItem_MarksItComplete()
    {
        var item = await _store.AddAsync("Task");

        await _store.SetCompleteAsync(item.Id, true);

        var items = await _store.GetAllAsync();
        Assert.True(items.Single().IsComplete);
    }

    [Fact]
    public async Task DeleteAsync_ExistingItem_RemovesItFromStore()
    {
        var item = await _store.AddAsync("Task");

        await _store.DeleteAsync(item.Id);

        var items = await _store.GetAllAsync();
        Assert.Empty(items);
    }
}
