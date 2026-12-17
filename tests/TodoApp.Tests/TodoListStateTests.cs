using TodoApp.Services;

namespace TodoApp.Tests;

public class TodoListStateTests
{
    [Fact]
    public void DeleteItem_OneItemOfSeveral_RemovesOnlyThatItem()
    {
        // Arrange
        var state = new TodoListState();
        var initialCount = state.Items.Count;
        var targetId = state.Items[0].Id;

        // Act
        state.DeleteItem(targetId);

        // Assert
        Assert.Equal(initialCount - 1, state.Items.Count);
        Assert.DoesNotContain(state.Items, i => i.Id == targetId);
    }
}
