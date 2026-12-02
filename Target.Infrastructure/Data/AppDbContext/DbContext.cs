namespace Target.Infrastructure.Data.AppDbContext;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CustomerEntitie> Customers { get; set; }
    public DbSet<ProductEntitie> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CustomerEntitie>()
            .HasMany(c => c.Product)
            .WithMany(p => p.Customer)
            .UsingEntity(j => j.ToTable("CustomerProduct"));
    }
}