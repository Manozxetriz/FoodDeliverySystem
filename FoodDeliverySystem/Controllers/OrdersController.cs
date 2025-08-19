using BusinessLayer.Services;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.ViewModels.OrderViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IMenuItemService _menuItemService;
        private readonly IRabbitMqService _rabbitMqService;
        public OrdersController(IOrderService orderService, IMenuItemService menuItemService, IRabbitMqService rabbitMqService)
        {
            _orderService = orderService;
            _menuItemService = menuItemService;
            _rabbitMqService = rabbitMqService;
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> PlaceOrder(CreateOrderVM createordervm)
        {
            var result = await _orderService.PlaceOrderAsync(createordervm, User);

            if (result.Success)
            {
                var ordermessage = new OrderMessage
                {
                    OrderId = result.OrderId,
                    RestaurantId = createordervm.RestaurantId,
                    Items = createordervm.Items,
                    Action = "NewOrder"
                };

                _rabbitMqService.Publish("new-orders", ordermessage);
                TempData["PlacedOrderId"] = result.OrderId;
                return RedirectToAction("Details", "Restaurant", new { id = createordervm.RestaurantId });
            }

            
            ModelState.AddModelError("", result.ErrorMessage);
            return View("~/Views/Restaurant/Details.cshtml", createordervm);
        }


        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> DeleteOrderItem(int orderItemId, int orderId)
        {
            try
            {
                await _orderService.DeleteOrderItemAsync(orderItemId);

                var placedOrder = await _orderService.GetOrderDetailsAsync(orderId);
                if (placedOrder == null)
                    return NotFound();

                var restaurantId = await _orderService.GetRestaurantIdByOrderIdAsync(orderId);

                TempData["PlacedOrderId"] = orderId;
                TempData["ShowOrderModal"] = true;

                return RedirectToAction("Details", "Restaurant", new { id = restaurantId });
            }
            catch (Exception ex)
            {

                TempData["Error"] = "An unexpected error occurred while deleting the item.";
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
