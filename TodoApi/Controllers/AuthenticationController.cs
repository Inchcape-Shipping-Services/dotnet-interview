using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/authentication")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IConfiguration _config;

        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationController(IConfiguration config, ILogger<AuthenticationController>? logger = null)
        {
            _config = config;
            _logger = logger ?? Microsoft.Extensions.Logging.Abstractions.NullLogger<AuthenticationController>.Instance;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // NOTE: Replace with real user validation
            if (request.Username == "admin" && request.Password == "password")
            {
                var token = GenerateToken(request.Username);
                _logger.LogInformation("User {User} logged in", request.Username);
                return Ok(new TokenResponse { Token = token });
            }

            _logger.LogWarning("Failed login attempt for user {User}", request.Username);
            return Unauthorized();
        }

        private string GenerateToken(string username)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = jwtSection.GetValue<string>("Key") ?? "b7f9c2e4a1d8f0b3e6c9a4d7f2b5c8e1";
            var issuer = jwtSection.GetValue<string>("Issuer") ?? "TodoApi";
            var audience = jwtSection.GetValue<string>("Audience") ?? "TodoApiUsers";
            var expireMinutes = jwtSection.GetValue<int>("ExpireMinutes", 60);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(ClaimTypes.Name, username)
            };

            var keyBytes = Encoding.UTF8.GetBytes(key);
            var creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
