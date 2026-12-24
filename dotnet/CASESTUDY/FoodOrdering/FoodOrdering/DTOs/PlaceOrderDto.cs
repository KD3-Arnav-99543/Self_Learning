
using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class PlaceOrderDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Cart cannot be empty")]
        public List<CartItemDto> CartItems { get; set; } = new();
    }
}
