using asp_lesson_introduction.Models;
using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Db;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<User>()
            .Property(e => e.Role)
            .HasConversion<string>();
    }
}