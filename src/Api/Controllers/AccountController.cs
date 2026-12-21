using System.Security.Cryptography;
using System.Text;
using Api.Abstractions;
using Api.Data;
using Api.Dtos;
using Api.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    public class AccountController(ApiDbContext context,
                                   ITokenService tokenService,
                                   IMapper mapper) : BaseApiController
    {
        [HttpPost("register")] //localhost:5001/api/account/register
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            if (await UserExists(registerDto.UserName))
            {
                return BadRequest("Username is taken");
            }

            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password));
            var passwordSalt = hmac.Key;

            var user = mapper.Map<User>(registerDto);
            user.UserName = registerDto.UserName.ToLower();
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var token = tokenService.Create(user);
            return Ok(new UserDto
            {
                Username = user.UserName,
                KnownAs = user.KnownAs,
                Token = token,            
            });
        }

        [HttpPost("login")] //localhost:5001/api/account/login
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.UserName.ToLower() == loginDto.UserName.ToLower());

            if (user is null)
            {
                return Unauthorized("Invalid username");
            }

            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i])
                {
                    return Unauthorized("Invalid password");
                }
            }

            var token = tokenService.Create(user);

            return Ok(new UserDto
            {
                Username = user.UserName,
                Token = token
            });
        }

        private async Task<bool> UserExists(string username, CancellationToken cancellationToken = default)
        {
            return await context.Users.AnyAsync(x => x.UserName.ToLower() == username.ToLower(), cancellationToken);
        }
    }
}
