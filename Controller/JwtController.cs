using Employee.Employee.BL.Interfaces;
using Employee.Employee.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Employee.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JwtController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public JwtController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("generate")]
        [Authorize(Roles = "Admin")]
        public IActionResult GenerateToken([FromBody] UserLogin login, [FromQuery] string role = "User")
        {
            var token = _jwtService.GenerateToken(login.Email, role);
            return Ok(new { Token = token });
        }

        [HttpGet("validate")]
        [Authorize]
        public IActionResult ValidateToken()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            if (identity == null || !identity.IsAuthenticated)
            {
                return Unauthorized("Invalid token");
            }

            var email = identity.FindFirst(ClaimTypes.Email)?.Value;
            var role = identity.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Message = "Token is valid",
                Email = email,
                Role = role
            });
        }
    }
}
