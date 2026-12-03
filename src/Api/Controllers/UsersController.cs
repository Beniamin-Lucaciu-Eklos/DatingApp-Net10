using Api.Data;
using Api.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(ApiDbContext context) : ControllerBase
    {
        [HttpGet] //localhost:5001/api/users
        public async Task<ActionResult<IReadOnlyList<User>>> GetUsers()
        {
            var users = await context.Users.AsNoTracking()
                                             .ToListAsync();
            return Ok(users);
        }

        [HttpGet("{id}")] //localhost:5001/api/users/bob-id
        public async Task<ActionResult<User>> GetUsers(string id)
        {
            var user = await context.Users.FindAsync(id);

            if (user is null) return NotFound();

            return Ok(user);
        }
    }
}
