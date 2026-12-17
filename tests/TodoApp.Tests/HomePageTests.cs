using Microsoft.AspNetCore.Mvc.Testing;

namespace TodoApp.Tests;

public class HomePageTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Home_page_renders_the_todo_heading()
    {
        var client = factory.CreateClient();

        var html = await client.GetStringAsync("/");

        Assert.Contains("<h1>Todo</h1>", html);
    }
}
