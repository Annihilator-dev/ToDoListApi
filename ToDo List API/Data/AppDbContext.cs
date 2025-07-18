using Microsoft.EntityFrameworkCore;
using ToDo_List_API.Models;

namespace ToDo_List_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<TodoItem> TodoItems  { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Tag> Tags           { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<TodoItem>()
                .HasMany(t => t.Tags)
                .WithMany(t => t.TodoItems);
        }
    }
}