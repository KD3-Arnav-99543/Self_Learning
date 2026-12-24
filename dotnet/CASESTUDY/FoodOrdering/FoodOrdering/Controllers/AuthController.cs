
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodOrdering.Models;
using FoodOrdering.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FoodOrdering.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // REGISTER API
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                string.IsNullOrWhiteSpace(dto.Mobile))
            {
                return BadRequest(
                    ResultHelper.Failure<object>("All fields are required!")
                );
            }

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest(
                    ResultHelper.Failure<object>("Email already registered!")
                );
            }

            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = hashedPassword,
                Mobile = dto.Mobile
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Registration successful!",
                userId = user.Uid
            }));
        }

        // LOGIN API
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "Email and password are required!"
                    )
                );
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null ||
                string.IsNullOrWhiteSpace(user.Password))
            {
                return Unauthorized(
                    ResultHelper.Failure<object>(
                        "Invalid email or password!"
                    )
                );
            }

            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!isPasswordValid)
            {
                return Unauthorized(
                    ResultHelper.Failure<object>(
                        "Invalid email or password!"
                    )
                );
            }

            var token = GenerateJwtToken(user);

            return Ok(ResultHelper.Success(new
            {
                message = "Login successful!",
                token = token,
                userId = user.Uid,
                name = user.Name,
                email = user.Email
            }));
        }

        // JWT TOKEN GENERATION
        private string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(jwtKey) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT configuration is missing."
                );
            }

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Uid.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    user.Name ?? string.Empty
                ),
                new Claim(
                    ClaimTypes.Email,
                    user.Email ?? string.Empty
                )
            };

            var expiryMinutes = Convert.ToDouble(
                _configuration["Jwt:ExpiryInMinutes"] ?? "60"
            );

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
