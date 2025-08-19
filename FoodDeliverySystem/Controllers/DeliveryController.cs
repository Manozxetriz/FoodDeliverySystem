using FoodDeliverySystem.Hubs;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FoodDeliverySystem.Controllers
{
    public class DeliveryController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IDriverService _driverService;
        private readonly IHubContext<OrderHub> _hubContext;

        public DeliveryController(IOrderService orderService, IDriverService driverService, IHubContext<OrderHub> hubContext)
        {
            _orderService = orderService;
            _driverService = driverService;
            _hubContext = hubContext;
        }
public async Task<IActionResult> ReadyOrders()
{
    var orders = await _orderService.GetOrdersByStatusAsync(OrderStatus.Ready);
    return View(orders);
}

        
        [HttpPost]
        public async Task<IActionResult> AssignDriver(int orderId)
        {
            var driver = await _driverService.GetAvailableDriverAsync();
            if (driver == null)
                return BadRequest("No available drivers found.");

            var assignSuccess = await _orderService.AssignDriverAsync(orderId, driver.ApplicationUserId);

            if (!assignSuccess)
            {
                return BadRequest("Failed to assign driver.");
            }

          

            await _hubContext.Clients.All.SendAsync("OrderAssigned", new
            {
                OrderId = orderId,
                Message = "Driver has been assigned to order."
            });

            return Ok(new { success = true });
        }


    }
}
