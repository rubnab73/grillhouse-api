using GrillHouse.Api.Dtos;
using GrillHouse.Api.Extensions;
using GrillHouse.Api.Models;
using GrillHouse.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace GrillHouse.Api.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public class AuthController(
    UserManager<AppUser> userManager,
    JwtTokenService tokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthTokenResponseDto>> Register(RegisterRequestDto dto)
    {
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName.Trim()
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return ValidationProblem(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    ["Identity"] = result.Errors.Select(e => e.Description).ToArray()
                }));
        }

        await userManager.AddToRoleAsync(user, "Customer");
        var roles = new[] { "Customer" };
        var (token, expires) = tokenService.IssueToken(user, roles);

        return Ok(new AuthTokenResponseDto(token, expires, user.Email!, user.FullName, roles));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthTokenResponseDto>> Login(LoginRequestDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Problem(
                detail: "Invalid email or password.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var roles = (await userManager.GetRolesAsync(user)).ToArray();
        var (token, expires) = tokenService.IssueToken(user, roles);

        return Ok(new AuthTokenResponseDto(token, expires, user.Email!, user.FullName, roles));
    }

    [Authorize]
    [DisableRateLimiting]
    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserDto>> Me()
    {
        var user = await userManager.FindByIdAsync(User.GetUserId());
        if (user is null)
            return Unauthorized();

        var roles = (await userManager.GetRolesAsync(user)).ToArray();
        return Ok(new CurrentUserDto(user.Id, user.Email!, user.FullName, roles));
    }
}