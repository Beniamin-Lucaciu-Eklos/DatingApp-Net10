namespace Api.Dtos;

public class UserDto
{
    public string Username { get; set; } = null!;
    public string Token { get; set; } = null!;

    public string KnownAs { get; set; } = null!;
}