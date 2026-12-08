using GrillHouse.Api.Dtos;
using GrillHouse.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GrillHouse.Api.Controllers;

[ApiController]
[Route("api/dishes")]
public class DishesController(MenuService menu) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<DishDto>>> Browse([FromQuery] DishQueryParams query) =>
        Ok(await menu.SearchDishesAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DishDto>> GetById(int id)
    {
        var dish = await menu.GetDishByIdAsync(id);
        return dish is null
            ? Problem(detail: $"Dish #{id} was not found.", statusCode: StatusCodes.Status404NotFound)
            : Ok(dish);
    }
}