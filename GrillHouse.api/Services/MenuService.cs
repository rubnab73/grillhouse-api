using GrillHouse.Api.Data;
using GrillHouse.Api.Dtos;
using GrillHouse.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GrillHouse.Api.Services;

public class MenuService(GrillHouseDbContext db)
{
    public async Task<IReadOnlyList<CategorySummaryDto>> GetCategoriesAsync() =>
        await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategorySummaryDto(
                c.Id,
                c.Name,
                c.DisplayOrder,
                c.Dishes.Count(d => d.IsAvailable)))
            .ToListAsync();

    public async Task<PaginatedResponse<DishDto>> SearchDishesAsync(DishQueryParams q)
    {
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 50);

        var query = db.Dishes
            .Include(d => d.Category)
            .AsNoTracking();

        if (q.CategoryId is int cid)
            query = query.Where(d => d.CategoryId == cid);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = $"%{q.Search.Trim()}%";
            query = query.Where(d =>
                EF.Functions.ILike(d.Name, term) ||
                EF.Functions.ILike(d.Description, term));
        }

        if (!string.IsNullOrWhiteSpace(q.Spice) &&
            Enum.TryParse<SpiceLevel>(q.Spice, ignoreCase: true, out var spice))
        {
            query = query.Where(d => d.SpiceLevel == spice);
        }

        if (q.MaxPrice is decimal maxPrice)
            query = query.Where(d => d.Price <= maxPrice);

        if (q.AvailableOnly)
            query = query.Where(d => d.IsAvailable);

        var total = await query.CountAsync();

        var ordered = q.SortBy?.ToLowerInvariant() switch
        {
            "price_asc"  => query.OrderBy(d => d.Price).ThenBy(d => d.Name),
            "price_desc" => query.OrderByDescending(d => d.Price).ThenBy(d => d.Name),
            "prep_time"  => query.OrderBy(d => d.PrepMinutes).ThenBy(d => d.Name),
            _            => query.OrderBy(d => d.Category.DisplayOrder).ThenBy(d => d.Name)
        };

        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DishDto(
                d.Id,
                d.Name,
                d.Description,
                d.Price,
                d.PrepMinutes,
                d.SpiceLevel.ToString(),
                d.ImageUrl,
                d.IsAvailable,
                d.Category.Name))
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        return new PaginatedResponse<DishDto>(items, page, pageSize, total, totalPages);
    }

    public async Task<DishDto?> GetDishByIdAsync(int id) =>
        await db.Dishes
            .Include(d => d.Category)
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DishDto(
                d.Id,
                d.Name,
                d.Description,
                d.Price,
                d.PrepMinutes,
                d.SpiceLevel.ToString(),
                d.ImageUrl,
                d.IsAvailable,
                d.Category.Name))
            .FirstOrDefaultAsync();
}