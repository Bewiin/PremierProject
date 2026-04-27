
using Microsoft.EntityFrameworkCore;
using PremierProject.Models;

namespace PremierProject.Models
{
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options)
            : base(options)
        {
        }

        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<PremierProject.Models.Students> Students { get; set; } = default!;
    }
}
