using GrillHouse.Api.Common;
using GrillHouse.Api.Data;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GrillHouse.Api.Services;

public class OrderService(GrillHouseDbContext db)
{
    public async Task<ServiceResult<OrderDetailsDto>> CheckoutAsync(string userId, CheckoutRequestDto dto)
    {
        var basket = await db.BasketItems
            .Where(b => b.UserId == userId)
            .Include(b => b.Dish)
            .ToListAsync();

        if (basket.Count == 0)
            return ServiceResult<OrderDetailsDto>.BadRequest("Your basket is empty.");

        var unavailable = basket
            .Where(b => !b.Dish.IsAvailable)
            .Select(b => b.Dish.Name)
            .ToList();

        if (unavailable.Count > 0)
            return ServiceResult<OrderDetailsDto>.BadRequest(
                $"No longer available: {string.Join(", ", unavailable)}");

        await using var tx = await db.Database.BeginTransactionAsync();

        var now = DateTime.UtcNow;
        var subtotal = basket.Sum(b => b.Dish.Price * b.Quantity);
        var deliveryFee = subtotal >= BasketService.FreeDeliveryThreshold
            ? 0m
            : BasketService.StandardDeliveryFee;

        var order = new CustomerOrder
        {
            OrderNumber = $"GH-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            UserId = userId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Stage = OrderStage.Pending,
            DeliveryAddress = dto.DeliveryAddress.Trim(),
            Subtotal = subtotal,
            DeliveryFee = deliveryFee,
            TotalAmount = subtotal + deliveryFee,
            Items = basket.Select(b => new OrderItem
            {
                DishId = b.DishId,
                DishNameSnapshot = b.Dish.Name,
                UnitPrice = b.Dish.Price,
                Quantity = b.Quantity
            }).ToList()
        };

        db.Orders.Add(order);
        db.BasketItems.RemoveRange(basket);

        await db.SaveChangesAsync();
        await tx.CommitAsync();

        var created = await GetOrderByIdAsync(order.Id, userId);
        return ServiceResult<OrderDetailsDto>.Ok(created!);
    }

    public async Task<IReadOnlyList<OrderDetailsDto>> GetMyOrdersAsync(string userId) =>
        await db.Orders
            .Where(o => o.UserId == userId)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAtUtc)
            .Select(o => new OrderDetailsDto(
                o.Id,
                o.OrderNumber,
                o.CreatedAtUtc,
                o.UpdatedAtUtc,
                o.Stage.ToString(),
                o.DeliveryAddress,
                o.Subtotal,
                o.DeliveryFee,
                o.TotalAmount,
                o.Items.Select(i => new OrderItemDto(
                    i.DishId,
                    i.DishNameSnapshot,
                    i.UnitPrice,
                    i.Quantity,
                    i.UnitPrice * i.Quantity)).ToList()))
            .ToListAsync();

    public async Task<OrderDetailsDto?> GetOrderByIdAsync(int orderId, string userId) =>
        await db.Orders
            .Where(o => o.Id == orderId && o.UserId == userId)
            .AsNoTracking()
            .Select(o => new OrderDetailsDto(
                o.Id,
                o.OrderNumber,
                o.CreatedAtUtc,
                o.UpdatedAtUtc,
                o.Stage.ToString(),
                o.DeliveryAddress,
                o.Subtotal,
                o.DeliveryFee,
                o.TotalAmount,
                o.Items.Select(i => new OrderItemDto(
                    i.DishId,
                    i.DishNameSnapshot,
                    i.UnitPrice,
                    i.Quantity,
                    i.UnitPrice * i.Quantity)).ToList()))
            .FirstOrDefaultAsync();

    public async Task<ServiceResult<OrderDetailsDto>> CancelOrderAsync(int orderId, string userId)
    {
        var order = await db.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order is null)
            return ServiceResult<OrderDetailsDto>.NotFound($"Order #{orderId} was not found.");

        if (order.Stage != OrderStage.Pending)
            return ServiceResult<OrderDetailsDto>.Conflict(
                $"Only Pending orders can be cancelled (current stage: {order.Stage}).");

        order.Stage = OrderStage.Cancelled;
        order.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return ServiceResult<OrderDetailsDto>.Ok((await GetOrderByIdAsync(order.Id, userId))!);
    }
}