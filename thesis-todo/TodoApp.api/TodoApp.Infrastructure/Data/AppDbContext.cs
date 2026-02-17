using Microsoft.EntityFrameworkCore;
using TodoApp.api.Domain.Models;
namespace TodoApp.Infrastructure.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            
        }
        public DbSet<TodoItem> TodoItems => Set<TodoItem>();
    }
}
