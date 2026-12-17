using Microsoft.EntityFrameworkCore;
using TodoApp.Components;
using TodoApp.Contracts;
using TodoApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "todos.db");
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddTransient<ITodoStore, TodoStore>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    await db.Database.EnsureCreatedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// Lets the test project start the app with WebApplicationFactory.
public partial class Program { }
