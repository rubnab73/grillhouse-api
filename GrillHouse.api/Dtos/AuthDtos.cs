using System.ComponentModel.DataAnnotations;

namespace GrillHouse.Api.Dtos;

public record RegisterRequestDto(
    [Required, MaxLength(80)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password);

public record LoginRequestDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthTokenResponseDto(
    string Token,
    DateTime ExpiresAtUtc,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles);

public record CurrentUserDto(
    string Id,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles);