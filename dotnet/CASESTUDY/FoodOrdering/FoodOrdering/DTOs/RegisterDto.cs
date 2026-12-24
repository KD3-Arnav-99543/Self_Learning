
using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(20, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Mobile must contain exactly 10 digits")]
        public string Mobile { get; set; } = string.Empty;
    }
}
