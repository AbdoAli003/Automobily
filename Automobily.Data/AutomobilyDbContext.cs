using Automobily.Data.Identity;
using Automobily.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Automobily.Data;

public class AutomobilyDbContext : IdentityDbContext<ApplicationUser>
{
    public AutomobilyDbContext()
    {

    }
    public AutomobilyDbContext(DbContextOptions<AutomobilyDbContext> options)
    : base(options)
    {
    }
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<CarImage> CarImages => Set<CarImage>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CarBrand> CarBrands => Set<CarBrand>();
    public DbSet<CarModel> CarModels => Set<CarModel>();
    private const string database = "Automobily.db";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source=../{database}");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<Customer>(c => c.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}