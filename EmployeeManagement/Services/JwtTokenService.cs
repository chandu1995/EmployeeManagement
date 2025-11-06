using EmployeeManagement.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeManagement.Services
{
    public class JwtTokenService
    {
        private readonly IConfiguration _config;
        public JwtTokenService(IConfiguration config) => _config = config;
        public string GenerateToken(AppUser user)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
 {
 new Claim(ClaimTypes.Name, user.Username),
 new Claim(JwtRegisteredClaimNames.Sub, user.Username)
 };
            foreach (var role in user.Roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            var expires =
            DateTime.UtcNow.AddMinutes(double.Parse(jwt["DurationMinutes"] ?? "60"));
            var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],

           claims: claims,
            expires: expires,
            signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
           }
    }
    }
