
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FoodOrdering.Models;
using FoodOrdering.DTOs;
using System.Security.Claims;

namespace FoodOrdering.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        private bool TryGetUserId(out int userId)
        {
            var claim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(claim, out userId);
        }

        // PLACE ORDER USING CART
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(
            PlaceOrderDto dto)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            if (dto.CartItems == null || !dto.CartItems.Any())
                return BadRequest(
                    ResultHelper.Failure<object>("Cart cannot be empty")
                );

            if (dto.CartItems.Any(x => x.Quantity <= 0))
                return BadRequest(
                    ResultHelper.Failure<object>("Invalid quantity")
                );

            if (dto.CartItems.Select(x => x.Fid).Distinct().Count()
                != dto.CartItems.Count)
            {
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "Duplicate food items are not allowed"
                    )
                );
            }

            var foodIds = dto.CartItems
                .Select(x => x.Fid)
                .ToList();

            var foods = await _context.Foods
                .Where(f => foodIds.Contains(f.Fid))
                .ToListAsync();

            if (foods.Count != foodIds.Count)
                return BadRequest(
                    ResultHelper.Failure<object>(
                        "One or more food items were not found"
                    )
                );

            decimal totalAmount = 0;

            foreach (var item in dto.CartItems)
            {
                var food = foods.First(f => f.Fid == item.Fid);

                totalAmount +=
                    (food.Price ?? 0m) * item.Quantity;
            }

            var order = new Order
            {
                Uid = userId,
                Odate = DateTime.Now,
                TotalAmount = totalAmount
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in dto.CartItems)
            {
                var detail = new OrderDetail
                {
                    Oid = order.Oid,
                    Fid = item.Fid,
                    Quantity = item.Quantity
                };

                _context.OrderDetails.Add(detail);
            }

            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Order placed successfully!",
                orderId = order.Oid,
                totalAmount = totalAmount
            }));
        }

        // GET LOGGED-IN USER ORDERS
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            var orders = await _context.Orders
                .Where(o => o.Uid == userId)
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.Odate)
                .ToListAsync();

            return Ok(ResultHelper.Success(orders));
        }

        // GET ORDER BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(
                    o => o.Oid == id && o.Uid == userId
                );

            if (order == null)
                return NotFound(
                    ResultHelper.Failure<object>("Order not found")
                );

            return Ok(ResultHelper.Success(order));
        }

        // CANCEL ORDER
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            if (!TryGetUserId(out int userId))
                return Unauthorized(
                    ResultHelper.Failure<object>("Invalid user token")
                );

            var order = await _context.Orders
                .FirstOrDefaultAsync(
                    o => o.Oid == id && o.Uid == userId
                );

            if (order == null)
                return NotFound(
                    ResultHelper.Failure<object>("Order not found")
                );

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                message = "Order cancelled successfully!"
            }));
        }
    }
}