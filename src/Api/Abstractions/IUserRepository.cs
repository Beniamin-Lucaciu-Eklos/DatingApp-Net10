using System;
using Api.Dtos;
using Api.Entities;

namespace Api.Abstractions;

public interface IUserRepository
{
    void Update(User user);

    Task<bool> SaveChangesAsync();

    Task<IEnumerable<User>> GetAllAsync();

    Task<User?> GetByIdAsync(string userId);

    Task<User?> GetByUsernameAsync(string username);

    Task<IEnumerable<MemberDto>> GetMembersAsync();

    Task<MemberDto?> GetMemberAsync(string userName);
}
