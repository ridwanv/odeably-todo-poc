using TodoApp.Components;
using TodoApp.Contracts;
using TodoApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ITodoListState, TodoListState>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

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
