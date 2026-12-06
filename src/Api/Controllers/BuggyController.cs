using Api.Data;
using Api.Dtos;
using Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class BuggyController(ApiDbContext context) : BaseApiController
    {
        [Authorize]
        [HttpGet("auth")]
        public ActionResult<string> GetAuth() => "secret text";

        [HttpGet("not-found")]
        public ActionResult<User> GetNotFound()
        {
            var thing = context.Users.Find("-1");

            if (thing is null) return NotFound();

            return thing;
        }

        [HttpGet("server-error")]
        public ActionResult<User> GetServerError()
        {
            var thing = context.Users.Find(-1) ?? throw new Exception("A bad thing has happened");
            return thing;
        }

        [HttpGet("bad-request")]
        public ActionResult<string> GetBadRequest()
        {
            return BadRequest("This was not a qood request");
        }

        [HttpGet("validation-error")]
        public ActionResult<string> GetValidationError(RegisterDto registerDto)
        {
            return BadRequest("This was not a qood request");
        }
    }
}
