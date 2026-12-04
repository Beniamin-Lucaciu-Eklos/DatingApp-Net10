using System;
using Api.Entities;

namespace Api.Abstractions;

public interface ITokenService
{
    string Create(User user);
}
