using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GrillHouse.Api.Data;

public class GrillHouseDbContext(DbContextOptions<GrillHouseDbContext> options) : DbContext(options)
{
    public DbSet<MenuCategory> Categories => Set<MenuCategory>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<BasketItem> BasketItems => Set<BasketItem>();
    public DbSet<CustomerOrder> Orders => Set<CustomerOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GrillHouseDbContext).Assembly);
    }
}