using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Repositories;
using EcommerceMVC.Models;
using System.Threading.Tasks;

namespace EcommerceMVC.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderRepository orderRepository, ILogger<OrderController> logger)
        {
            _orderRepository = orderRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            int userId = GetUserId();
            var orders = await _orderRepository.GetUserOrders(userId);
            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderRepository.GetOrderById(id);
            if (order == null)
            {
                return NotFound();
            }

            // Verify that the order belongs to the current user
            int userId = GetUserId();
            if (order.UserId != userId)
            {
                return Unauthorized();
            }

            return View(order);
        }

        private int GetUserId()
        {
            // Get user ID from session or claims
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                // Try to get from User claims if using Identity
                var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (claim != null && int.TryParse(claim.Value, out int id))
                {
                    return id;
                }
                return 0;
            }
            return userId.Value;
        }
    }
}