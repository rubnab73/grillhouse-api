using GrillHouse.Api.Common;
using GrillHouse.Api.Data;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GrillHouse.Api.Services;

public class AdminService(GrillHouseDbContext db)
{
    private static readonly Dictionary<OrderStage, OrderStage[]> AllowedTransitions = new()
    {
        [OrderStage.Pending]        = [OrderStage.Grilling, OrderStage.Cancelled],
        [OrderStage.Grilling]       = [OrderStage.Packing, OrderStage.Cancelled],
        [OrderStage.Packing]        = [OrderStage.OutForDelivery],
        [OrderStage.OutForDelivery] = [OrderStage.Completed],
        [OrderStage.Completed]      = [],
        [OrderStage.Cancelled]      = []
    };

    public async Task<ServiceResult<IReadOnlyList<OrderDetailsDto>>> GetOrdersAsync(string? stage)
    {
        OrderStage? filter = null;
        if (!string.IsNullOrWhiteSpace(stage))
        {
            if (!Enum.TryParse<OrderStage>(stage, ignoreCase: true, out var parsed))
            {
                var allowed = string.Join(", ", Enum.GetNames<OrderStage>());
                return ServiceResult<IReadOnlyList<OrderDetailsDto>>.BadRequest(
                    $"Unknown stage '{stage}'. Allowed values: {allowed}.");
            }
            filter = parsed;
        }

        var orders = await db.Orders
            .Where(o => filter == null || o.Stage == filter)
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

        return ServiceResult<IReadOnlyList<OrderDetailsDto>>.Ok(orders);
    }

    public async Task<ServiceResult<OrderStageUpdatedDto>> AdvanceOrderStageAsync(int orderId, UpdateOrderStageDto dto)
    {
        if (!Enum.TryParse<OrderStage>(dto.Stage, ignoreCase: true, out var nextStage))
        {
            var allowed = string.Join(", ", Enum.GetNames<OrderStage>());
            return ServiceResult<OrderStageUpdatedDto>.BadRequest(
                $"Unknown stage '{dto.Stage}'. Allowed values: {allowed}.");
        }

        var order = await db.Orders.FindAsync(orderId);
        if (order is null)
            return ServiceResult<OrderStageUpdatedDto>.NotFound($"Order #{orderId} was not found.");

        var validTargets = AllowedTransitions[order.Stage];
        if (!validTargets.Contains(nextStage))
        {
            var nextAllowed = validTargets.Length == 0
                ? "none (terminal stage)"
                : string.Join(", ", validTargets);
            return ServiceResult<OrderStageUpdatedDto>.Conflict(
                $"Cannot move order from {order.Stage} to {nextStage}. Allowed next: {nextAllowed}.");
        }

        order.Stage = nextStage;
        order.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return ServiceResult<OrderStageUpdatedDto>.Ok(
            new OrderStageUpdatedDto(order.Id, order.OrderNumber, order.Stage.ToString(), order.UpdatedAtUtc));
    }

    public async Task<ServiceResult<DishDto>> CreateDishAsync(SaveDishDto dto)
    {
        var check = await ValidateDishInputAsync(dto);
        if (!check.IsSuccess)
            return ServiceResult<DishDto>.BadRequest(check.ErrorMessage!);

        var (spice, categoryName) = check.Value;
        var dish = new Dish
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            PrepMinutes = dto.PrepMinutes,
            SpiceLevel = spice,
            ImageUrl = dto.ImageUrl?.Trim(),
            IsAvailable = dto.IsAvailable,
            CategoryId = dto.CategoryId
        };

        db.Dishes.Add(dish);
        await db.SaveChangesAsync();

        return ServiceResult<DishDto>.Ok(MapDishDto(dish, categoryName));
    }

    public async Task<ServiceResult<DishDto>> UpdateDishAsync(int id, SaveDishDto dto)
    {
        var dish = await db.Dishes.FindAsync(id);
        if (dish is null)
            return ServiceResult<DishDto>.NotFound($"Dish #{id} was not found.");

        var check = await ValidateDishInputAsync(dto);
        if (!check.IsSuccess)
            return ServiceResult<DishDto>.BadRequest(check.ErrorMessage!);

        var (spice, categoryName) = check.Value;
        dish.Name = dto.Name.Trim();
        dish.Description = dto.Description.Trim();
        dish.Price = dto.Price;
        dish.PrepMinutes = dto.PrepMinutes;
        dish.SpiceLevel = spice;
        dish.ImageUrl = dto.ImageUrl?.Trim();
        dish.IsAvailable = dto.IsAvailable;
        dish.CategoryId = dto.CategoryId;

        await db.SaveChangesAsync();

        return ServiceResult<DishDto>.Ok(MapDishDto(dish, categoryName));
    }

    public async Task<ServiceResult<DishAvailabilityResultDto>> SetDishAvailabilityAsync(int id, bool isAvailable)
    {
        var dish = await db.Dishes.FindAsync(id);
        if (dish is null)
            return ServiceResult<DishAvailabilityResultDto>.NotFound($"Dish #{id} was not found.");

        dish.IsAvailable = isAvailable;
        await db.SaveChangesAsync();

        return ServiceResult<DishAvailabilityResultDto>.Ok(
            new DishAvailabilityResultDto(dish.Id, dish.Name, dish.IsAvailable));
    }

    public async Task<ServiceResult<DeleteDishResultDto>> DeleteDishAsync(int id)
    {
        var dish = await db.Dishes.FindAsync(id);
        if (dish is null)
            return ServiceResult<DeleteDishResultDto>.NotFound($"Dish #{id} was not found.");

        var hasHistory = await db.OrderItems.AnyAsync(i => i.DishId == id);
        if (hasHistory)
        {
            dish.IsAvailable = false;
            await db.SaveChangesAsync();
            return ServiceResult<DeleteDishResultDto>.Ok(new DeleteDishResultDto(
                Deleted: false,
                Archived: true,
                Message: "Dish has historical orders; marked unavailable instead."));
        }

        db.Dishes.Remove(dish);
        await db.SaveChangesAsync();
        return ServiceResult<DeleteDishResultDto>.Ok(new DeleteDishResultDto(Deleted: true, Archived: false));
    }

    private async Task<ServiceResult<(SpiceLevel Spice, string CategoryName)>> ValidateDishInputAsync(SaveDishDto dto)
    {
        if (!Enum.TryParse<SpiceLevel>(dto.SpiceLevel, ignoreCase: true, out var spice))
        {
            return ServiceResult<(SpiceLevel, string)>.BadRequest(
                $"Invalid spice level '{dto.SpiceLevel}'. Allowed: {string.Join(", ", Enum.GetNames<SpiceLevel>())}.");
        }

        var category = await db.Categories.FindAsync(dto.CategoryId);
        if (category is null)
            return ServiceResult<(SpiceLevel, string)>.BadRequest($"Category #{dto.CategoryId} does not exist.");

        return ServiceResult<(SpiceLevel, string)>.Ok((spice, category.Name));
    }

    private static DishDto MapDishDto(Dish dish, string categoryName) =>
        new(dish.Id, dish.Name, dish.Description, dish.Price,
            dish.PrepMinutes, dish.SpiceLevel.ToString(), dish.ImageUrl,
            dish.IsAvailable, categoryName);
}