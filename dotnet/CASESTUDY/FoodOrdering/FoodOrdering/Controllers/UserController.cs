
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FoodOrdering.Models;
using FoodOrdering.DTOs;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace FoodOrdering.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // GET USER PROFILE
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Uid == userId);

            if (user == null)
                return NotFound(
                    ResultHelper.Failure<object>("User not found")
                );

            return Ok(ResultHelper.Success(new
            {
                user.Uid,
                user.Name,
                user.Email,
                user.Mobile
            }));
        }

        // UPDATE MOBILE
        [HttpPut("update-mobile")]
        public async Task<IActionResult> UpdateMobile(
            UpdateMobileDto dto)
        {
            var userIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            if (string.IsNullOrWhiteSpace(dto.Mobile) ||
                !Regex.IsMatch(dto.Mobile, @"^[0-9]{10}$"))
            {
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "Enter a valid 10-digit mobile number"
                    )
                );
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Uid == userId);

            if (user == null)
                return NotFound(
                    ResultHelper.Failure<object>("User not found")
                );

            user.Mobile = dto.Mobile;

            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Mobile number updated successfully!"
            }));
        }

        // DELETE USER ACCOUNT
        [HttpDelete("delete-account")]
        public async Task<IActionResult> DeleteAccount()
        {
            var userIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Uid == userId);

            if (user == null)
                return NotFound(
                    ResultHelper.Failure<object>("User not found")
                );

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Account deleted successfully!"
            }));
        }
    }
}
