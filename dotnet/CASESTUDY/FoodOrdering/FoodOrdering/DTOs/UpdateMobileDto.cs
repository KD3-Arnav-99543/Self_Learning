using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class UpdateMobileDto
    {
        [Required]
        [RegularExpression(@"^[0-9]{10}$")]
        public string Mobile { get; set; } = string.Empty;
    }
}