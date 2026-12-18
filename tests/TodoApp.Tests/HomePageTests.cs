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

    [Fact]
    public async Task Home_page_shows_empty_list_message_when_no_items_exist()
    {
        var client = factory.CreateClient();

        var html = await client.GetStringAsync("/");

        Assert.Contains("Nothing to do yet.", html);
    }
}
