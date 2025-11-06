using EmployeeManagement.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;


namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserSevice _users;
        private readonly JwtTokenService _jwt;
        public AuthController(IUserSevice users, JwtTokenService jwt)
        {
            _users = users;
            _jwt = jwt;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            var user = _users.ValidateCredentials(req.Username, req.Password);
            if (user == null) return Unauthorized(new
            {
                message = "Invalid credentials" });
            var token = _jwt.GenerateToken(user);
            return Ok(new { token, username = user.Username, roles = user.Roles });
        }
    }
}
