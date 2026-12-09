using System.Security.Claims;
using Api.Abstractions;
using Api.Dtos;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    public class UsersController(IUserRepository userRepository, IMapper mapper) : BaseApiController
    {
        [HttpGet] //localhost:5001/api/users
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetUsers()
        {
            var members = await userRepository.GetMembersAsync();
            return Ok(members);
        }

        [HttpGet("{username}")] //localhost:5001/api/users/bob-id
        public async Task<ActionResult<MemberDto>> GetUser(string userName)
        {
            var member = await userRepository.GetMemberAsync(userName);

            if (member is null) return NotFound();

            return member;
        }

        [HttpPut]
        public async Task<ActionResult> UpdateMemberAsync(MemberUpdateDto dto)
        {
            var userName = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userName is null)
                return BadRequest("No username found in token");

            var user = await userRepository.GetByUsernameAsync(userName);

            if (user is null)
                return BadRequest("user could not find user");

            mapper.Map(dto, user);

            if (await userRepository.SaveChangesAsync())
                return NoContent();

            return BadRequest("failed to update user");
        }
    }
}
