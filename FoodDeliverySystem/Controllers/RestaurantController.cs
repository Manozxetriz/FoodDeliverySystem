using FoodDeliverySystem.Hubs;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;
using GlobalEntityLayer.Models.Enums;
using GlobalEntityLayer.ViewModels.DashBoard;
using GlobalEntityLayer.ViewModels.MenuItemViewModel;
using GlobalEntityLayer.ViewModels.OrderViewModel;
using GlobalEntityLayer.ViewModels.RestaurantViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FoodDeliverySystem.Controllers
{
   
    public class RestaurantController : Controller
    {
        private readonly IMenuItemService _menuItemService;
        private readonly IOrderService _orderService;
        private readonly IHubContext<OrderHub> _hubContext;
        public RestaurantController(IMenuItemService menuItemService, IOrderService orderService, IHubContext<OrderHub> hubContext )

        {
            _menuItemService = menuItemService;
            _orderService = orderService;
            _hubContext = hubContext;
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var menuItems = await _menuItemService.GetMenuItemsByRestaurantIdAsync(id);

                var createordervm = new CreateOrderVM
                {
                    RestaurantId = id,
                    Items = menuItems.Select(m => new OrderItemInput { MenuItemId = m.Id, Quantity = 0 }).ToList()
                };

                ViewBag.MenuItems = menuItems;
                ViewBag.PlacedOrder = null; 

              
                if (User.Identity.IsAuthenticated)
                {
                    var userOrders = await _orderService.GetOrdersByCustomerAndRestaurantAsync(User, id);
                    var latestOrder = userOrders?.OrderByDescending(o => o.CreatedAt).FirstOrDefault();

                    if (latestOrder != null)
                    {
                        var placedOrder = await _orderService.GetOrderDetailsAsync(latestOrder.Id);
                        ViewBag.PlacedOrder = placedOrder;
                    }
                }

                return View(createordervm);
            }
            catch (Exception)
            {
                TempData["Error"] = "Something went wrong while loading the restaurant details.";
                return RedirectToAction("Index", "Home");
            }
        }


        [HttpPost]
        public async Task<IActionResult> DeleteOrderItem(int orderItemId, int orderId)
        {
            try
            {
                var success = await _orderService.DeleteOrderItemAsync(orderItemId);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to delete the order item.");
                }

                var restaurantId = await _orderService.GetRestaurantIdByOrderIdAsync(orderId);
                if (restaurantId == null)
                    return NotFound();

                return RedirectToAction("Details", new { id = restaurantId });
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while deleting the order item.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var restaurantId = await _menuItemService.GetRestaurantIdByUserAsync(User);
                var menuItems = await _menuItemService.GetMenuItemsByRestaurantIdAsync(restaurantId);
                var orders = await _orderService.GetOrdersByRestaurantIdAsync(restaurantId);

                var groupedOrders = orders
                    .GroupBy(o => o.Customer)
                    .Select(g => new GroupedOrderVM
                    {
                        Customer = g.Key,
                        Orders = g.ToList()
                    })
                    .ToList();

                var dashvm = new RestaurantDashboardVM
                {
                    MenuItem = menuItems,
                    Orders = orders,
                    GroupedOrders = groupedOrders
                };

                return View(dashvm);
            }
            catch (Exception ex)
            {
              
                TempData["Error"] = "An error occurred while loading the dashboard.";
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                // Attempt to update the order status
                var isUpdated = await _orderService.UpdateOrderStatus(orderId, status);
                if (!isUpdated)
                {
                    TempData["Error"] = "Failed to update order status.";
                    return RedirectToAction("Dashboard");
                }

                // Get the updated order details
                var order = await _orderService.GetOrderDetailsAsync(orderId);
                if (order != null && !string.IsNullOrWhiteSpace(order.CustomerId))
                {
                    // Notify the customer via SignalR
                    await _hubContext.Clients.User(order.CustomerId)
                        .SendAsync("ReceiveOrderStatusUpdate", status);
                }

                TempData["SuccessMessage"] = "Order status updated successfully.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                // Optionally log the exception: _logger.LogError(ex, "Error updating order status.");
                TempData["Error"] = "An error occurred while updating the order status.";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignDriver(int orderId, string driverId)
        {
            try
            {
                var result = await _orderService.AssignDriverAsync(orderId, driverId);

                if (!result)
                {
                    return NotFound("Order not found or assignment failed.");
                }

                // Optional: Notify customer via SignalR
                await _hubContext.Clients
                    .Group($"order-{orderId}")
                    .SendAsync("OrderStatusUpdated", new
                    {
                        orderId,
                        status = OrderStatus.OutForDelivery.ToString(),
                        driverId
                    });

                return Ok("Driver assigned and order set to OutForDelivery.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }


        [HttpGet]
        public IActionResult CreateMenuItem()
        {
            try
            {
                return View(new CreateMenuVM());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading the create menu item page.";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateMenuItem(CreateMenuVM menuItemVM)
        {
            if (!ModelState.IsValid)
                return View(menuItemVM);

            try
            {
                var restaurantId = await _menuItemService.GetRestaurantIdByUserAsync(User);
                menuItemVM.RestaurantId = restaurantId;

                var newmenuItem = new Menuitems
                {
                    Name = menuItemVM.Name,
                    Price = menuItemVM.Price,
                    RestaurantId = menuItemVM.RestaurantId
                };

                await _menuItemService.CreateMenuItemAsync(newmenuItem);
                TempData["SuccessMessage"] = "Menu item created successfully.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while creating the menu item.";
                return View(menuItemVM);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditMenuItem(int id)
        {
            try
            {
                var menuItem = await _menuItemService.GetMenuItemByIdAsync(id);
                var restaurantId = await _menuItemService.GetRestaurantIdByUserAsync(User);

                if (menuItem == null || menuItem.RestaurantId != restaurantId)
                    return Unauthorized();

                var editmenuvm = new EditMenuVM
                {
                    Id = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    RestaurantId = menuItem.RestaurantId
                };

                return View(editmenuvm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading the edit page.";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditMenuItem(EditMenuVM editmenuvm)
        {
            if (!ModelState.IsValid)
                return View(editmenuvm);

            try
            {
                var restaurantId = await _menuItemService.GetRestaurantIdByUserAsync(User);
                if (editmenuvm.RestaurantId != restaurantId)
                    return Unauthorized();

                var updatedItem = new Menuitems
                {
                    Id = editmenuvm.Id,
                    Name = editmenuvm.Name,
                    Price = editmenuvm.Price,
                    RestaurantId = editmenuvm.RestaurantId
                };

                await _menuItemService.UpdateMenuItemAsync(updatedItem);
                TempData["SuccessMessage"] = "Menu item updated successfully.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating the menu item.";
                return View(editmenuvm);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            try
            {
                var menuItem = await _menuItemService.GetMenuItemByIdAsync(id);
                var restaurantId = await _menuItemService.GetRestaurantIdByUserAsync(User);

                if (menuItem == null || menuItem.RestaurantId != restaurantId)
                    return Unauthorized();

                await _menuItemService.DeleteMenuItemAsync(id);
                TempData["SuccessMessage"] = "Menu item deleted successfully.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while deleting the menu item.";
                return RedirectToAction("Dashboard");
            }
        }

    }
}
