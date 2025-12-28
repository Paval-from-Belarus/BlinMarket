using BlinMarket.Models;
using Microsoft.EntityFrameworkCore;

namespace BlinMarket.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Year> Years { get; set; }
    public DbSet<Item> Items { get; set; }
}