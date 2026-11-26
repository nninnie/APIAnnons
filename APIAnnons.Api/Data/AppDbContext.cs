using APIAnnons.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace APIAnnons.Api.Data;

// Database context: connects the Ad entity to SQL Server through EF Core
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Ad> Ads => Set<Ad>();

    // Defines database rules that code-first cannot infer: column lengths and price precision
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ad>(entity =>
        {
            entity.Property(a => a.Title).HasMaxLength(100);
            entity.Property(a => a.Description).HasMaxLength(2000);
            entity.Property(a => a.Category).HasMaxLength(50);
            entity.Property(a => a.Location).HasMaxLength(100);
            entity.Property(a => a.Price).HasPrecision(18, 2);
        });
    }
}