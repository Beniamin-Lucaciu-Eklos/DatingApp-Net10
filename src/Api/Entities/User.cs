using System;

namespace Api.Entities;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public required string UserName { get; set; }

    public required byte[] PasswordHash { get; set; }

    public required byte[] PasswordSalt { get; set; }
}
