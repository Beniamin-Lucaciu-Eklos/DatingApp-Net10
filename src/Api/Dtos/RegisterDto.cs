using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public record RegisterDto(
    [Required] string UserName,
    [Required] string Password);
