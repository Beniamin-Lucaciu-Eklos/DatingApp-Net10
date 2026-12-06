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
        public async Task<ActionResult<MemberDto>> GetUsers(string userName)
        {
            var member = await userRepository.GetMemberAsync(userName);

            if (member is null) return NotFound();

            return member;
        }
    }
}
