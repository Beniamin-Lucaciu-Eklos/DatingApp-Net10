using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public record class LoginDto(
    [Required] string UserName,
    [Required] string Password);
