using Microsoft.EntityFrameworkCore;
using Könyvkölcsönző.Models;

public class AppDbContext : DbContext
{
    // Itt valósul meg a Dependency Injection! A beállításokat kívülről kapja.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Ezek a tulajdonságok felelnek meg a tábláidnak
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
}