using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Services;

public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
}
