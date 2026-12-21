using Microsoft.EntityFrameworkCore;
using TodoApp.Entities;

namespace TodoApp.Services;

public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<TodoEntity> Todos { get; set; } = null!;
}
