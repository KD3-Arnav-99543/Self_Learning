using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FoodOrdering.DTOs
{
    public class FoodCreateDto
    {
        [Required]
        [StringLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 99999)]
        public decimal Price { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        [Required]
        public IFormFile? Image { get; set; }
    }
}