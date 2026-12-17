using Microsoft.AspNetCore.Mvc.Testing;

namespace TodoApp.Tests;

public class HomePageTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_HomeRoute_RendersH1Title()
    {
        // Arrange
        var client = factory.CreateClient();

        // Act
        var html = await client.GetStringAsync("/");

        // Assert
        Assert.Contains("<h1>Todo</h1>", html);
    }

    [Fact]
    public async Task Get_HomeRoute_EachItemHasDeleteButtonAriaLabel()
    {
        // Arrange
        var client = factory.CreateClient();

        // Act
        var html = await client.GetStringAsync("/");

        // Assert
        Assert.Contains("aria-label=\"Delete Buy groceries\"", html);
        Assert.Contains("aria-label=\"Delete Walk the dog\"", html);
        Assert.Contains("aria-label=\"Delete Read a book\"", html);
    }
}
