
using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class CartItemDto
    {
        [Required]
        public int Fid { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
