using GrillHouse.Api.Dtos;
using GrillHouse.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GrillHouse.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(MenuService menu) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategorySummaryDto>>> GetAll() =>
        Ok(await menu.GetCategoriesAsync());
}