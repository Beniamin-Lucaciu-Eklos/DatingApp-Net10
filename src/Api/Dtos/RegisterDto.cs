using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public record RegisterDto(
    [Required] string? UserName,
    [Required] string? KnownAs,
    [Required] string? Gender,
    [Required] string? DateOfBirth,
    [Required] string? City,
    [Required] string? Country,
    [Required, StringLength(8, MinimumLength = 4)] string? Password);
