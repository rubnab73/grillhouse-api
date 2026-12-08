using GrillHouse.Api.Common;
using GrillHouse.Api.Data;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GrillHouse.Api.Services;

public class BasketService(GrillHouseDbContext db)
{
    public const decimal StandardDeliveryFee = 4.00m;
    public const decimal FreeDeliveryThreshold = 35.00m;

    public async Task<BasketDto> GetAsync(string userId)
    {
        var items = await db.BasketItems
            .Where(b => b.UserId == userId)
            .Include(b => b.Dish)
            .AsNoTracking()
            .OrderBy(b => b.Id)
            .Select(b => new BasketLineDto(
                b.DishId,
                b.Dish.Name,
                b.Dish.Price,
                b.Quantity,
                b.Dish.Price * b.Quantity,
                b.Notes,
                b.Dish.IsAvailable))
            .ToListAsync();

        var subtotal = items.Sum(i => i.LineTotal);
        var fee = subtotal == 0m || subtotal >= FreeDeliveryThreshold ? 0m : StandardDeliveryFee;

        return new BasketDto(items, items.Sum(i => i.Quantity), subtotal, fee, FreeDeliveryThreshold);
    }

    public async Task<ServiceResult<BasketDto>> AddItemAsync(string userId, AddBasketItemDto dto)
    {
        var dish = await db.Dishes.FindAsync(dto.DishId);
        if (dish is null)
            return ServiceResult<BasketDto>.NotFound($"Dish #{dto.DishId} does not exist.");

        if (!dish.IsAvailable)
            return ServiceResult<BasketDto>.BadRequest($"{dish.Name} is currently sold out.");

        var existing = await db.BasketItems
            .FirstOrDefaultAsync(b => b.UserId == userId && b.DishId == dto.DishId);

        if (existing is null)
        {
            db.BasketItems.Add(new BasketItem
            {
                UserId = userId,
                DishId = dto.DishId,
                Quantity = dto.Quantity,
                Notes = dto.Notes?.Trim()
            });
        }
        else
        {
            existing.Quantity = Math.Min(existing.Quantity + dto.Quantity, 25);
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                existing.Notes = dto.Notes.Trim();
        }

        await db.SaveChangesAsync();
        return ServiceResult<BasketDto>.Ok(await GetAsync(userId));
    }

    public async Task<ServiceResult<BasketDto>> UpdateItemAsync(string userId, int dishId, UpdateBasketItemDto dto)
    {
        var item = await db.BasketItems
            .FirstOrDefaultAsync(b => b.UserId == userId && b.DishId == dishId);

        if (item is null)
            return ServiceResult<BasketDto>.NotFound($"Dish #{dishId} is not in your basket.");

        item.Quantity = dto.Quantity;
        item.Notes = dto.Notes?.Trim();

        await db.SaveChangesAsync();
        return ServiceResult<BasketDto>.Ok(await GetAsync(userId));
    }

    public async Task<ServiceResult<BasketDto>> RemoveItemAsync(string userId, int dishId)
    {
        var removed = await db.BasketItems
            .Where(b => b.UserId == userId && b.DishId == dishId)
            .ExecuteDeleteAsync();

        if (removed == 0)
            return ServiceResult<BasketDto>.NotFound($"Dish #{dishId} is not in your basket.");

        return ServiceResult<BasketDto>.Ok(await GetAsync(userId));
    }

    public async Task<BasketDto> ClearAsync(string userId)
    {
        await db.BasketItems
            .Where(b => b.UserId == userId)
            .ExecuteDeleteAsync();

        return await GetAsync(userId);
    }
}