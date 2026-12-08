using System.ComponentModel.DataAnnotations;

namespace GrillHouse.Api.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required, MinLength(32)]
    public string Key { get; init; } = "";

    [Required]
    public string Issuer { get; init; } = "";

    [Required]
    public string Audience { get; init; } = "";

    [Range(5, 1440)]
    public int ExpiryMinutes { get; init; } = 240;
}