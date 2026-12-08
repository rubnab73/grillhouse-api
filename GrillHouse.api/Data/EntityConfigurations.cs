using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GrillHouse.Api.Data;

public class MenuCategoryConfiguration : IEntityTypeConfiguration<MenuCategory>
{
    public void Configure(EntityTypeBuilder<MenuCategory> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(80).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();
    }
}

public class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.Property(d => d.Name).HasMaxLength(120).IsRequired();
        builder.Property(d => d.Description).HasMaxLength(500).IsRequired();
        builder.Property(d => d.Price).HasPrecision(10, 2);
        builder.Property(d => d.ImageUrl).HasMaxLength(500);
        builder.Property(d => d.SpiceLevel).HasConversion<string>().HasMaxLength(20);
    }
}

public class BasketItemConfiguration : IEntityTypeConfiguration<BasketItem>
{
    public void Configure(EntityTypeBuilder<BasketItem> builder)
    {
        builder.Property(b => b.UserId).HasMaxLength(450).IsRequired();
        builder.Property(b => b.Notes).HasMaxLength(200);
        builder.HasIndex(b => new { b.UserId, b.DishId }).IsUnique();
    }
}

public class CustomerOrderConfiguration : IEntityTypeConfiguration<CustomerOrder>
{
    public void Configure(EntityTypeBuilder<CustomerOrder> builder)
    {
        builder.Property(o => o.OrderNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(o => o.OrderNumber).IsUnique();

        builder.Property(o => o.UserId).HasMaxLength(450).IsRequired();
        builder.HasIndex(o => o.UserId);

        builder.Property(o => o.DeliveryAddress).HasMaxLength(300).IsRequired();
        builder.Property(o => o.Stage).HasConversion<string>().HasMaxLength(30);

        builder.Property(o => o.Subtotal).HasPrecision(10, 2);
        builder.Property(o => o.DeliveryFee).HasPrecision(10, 2);
        builder.Property(o => o.TotalAmount).HasPrecision(10, 2);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(i => i.DishNameSnapshot).HasMaxLength(120).IsRequired();
        builder.Property(i => i.UnitPrice).HasPrecision(10, 2);

        // Prevent accidental deletion of a dish if orders still reference it
        builder.HasOne(i => i.Dish)
            .WithMany()
            .HasForeignKey(i => i.DishId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}