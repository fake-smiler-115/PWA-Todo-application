namespace backend.DbContext;

using Microsoft.EntityFrameworkCore;
using backend.Models;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }
    public DbSet<Todo> Todos { get; set; }
}   