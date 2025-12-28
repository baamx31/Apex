using Microsoft.EntityFrameworkCore;
using Apex.Catering.Models;

namespace Apex.Catering.Data;

public class CateringDbContext : DbContext
{
    public CateringDbContext(DbContextOptions<CateringDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoodItem> FoodItems => Set<FoodItem>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<MenuFoodItem> MenuFoodItems => Set<MenuFoodItem>();
    public DbSet<FoodBooking> FoodBookings => Set<FoodBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite key for many-to-many
        modelBuilder.Entity<MenuFoodItem>()
            .HasKey(mf => new { mf.MenuId, mf.FoodItemId });

        modelBuilder.Entity<MenuFoodItem>()
            .HasOne(mf => mf.Menu)
            .WithMany(m => m.MenuFoodItems)
            .HasForeignKey(mf => mf.MenuId);

        modelBuilder.Entity<MenuFoodItem>()
            .HasOne(mf => mf.FoodItem)
            .WithMany(f => f.MenuFoodItems)
            .HasForeignKey(mf => mf.FoodItemId);
    }
}
