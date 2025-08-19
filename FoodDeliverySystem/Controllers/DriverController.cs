using BusinessLayer.Services;
using FoodDeliverySystem.Hubs;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;
using GlobalEntityLayer.ViewModels.DriverVM;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace FoodDeliverySystem.Controllers
{
    public class DriverController : Controller
    {
        private readonly IDriverService _driverService;
        private readonly UserManager<ApplicationUser> _userManager;
        public readonly IOrderService _orderService;
        private readonly IHubContext<OrderHub> _hubContext;
        public DriverController(IDriverService driverService, UserManager<ApplicationUser> userManager, IOrderService orderService, IHubContext<OrderHub> hubContext)
        {
            _driverService = driverService;
            _userManager = userManager;
            _orderService = orderService;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return RedirectToAction("Login", "Account");

                var driver = await _driverService.GetDriverByUserIdAsync(user.Id);
                if (driver == null)
                    return NotFound();

                var orders = await _orderService.GetOrdersForDriverAsync(driver.ApplicationUserId);

                var driverdetailmodel = new DriverDetailsVM
                {
                    FullName = driver.FullName,
                    PhoneNumber = driver.PhoneNumber,
                    VehicleNumber = driver.VehicleNumber,
                    IsAvailable = driver.IsAvailable,
                    Orders = orders
                };

                return View(driverdetailmodel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An unexpected error occurred while loading the dashboard.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsDelivered(int orderId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Unauthorized();

                var driver = await _driverService.GetDriverByUserIdAsync(user.Id);
                if (driver == null) return Unauthorized();

                var success = await _orderService.UpdateOrderStatus(orderId, "Delivered");
                if (!success)
                {
                    TempData["Error"] = "Failed to update order status.";
                    return RedirectToAction("Index");
                }

                var order = await _orderService.GetOrderDetailsAsync(orderId);
                if (!string.IsNullOrEmpty(order?.CustomerId))
                {
                    await _hubContext.Clients.User(order.CustomerId)
                        .SendAsync("ReceiveOrderStatusUpdate", "Delivered");
                }

                TempData["SuccessMessage"] = "Order marked as Delivered.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while marking the order as delivered.";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var driver = await _driverService.GetDriverByUserIdAsync(user.Id);

                if (driver == null) return NotFound();

                var editordervm = new EditDriverVM
                {
                    PhoneNumber = driver.PhoneNumber,
                    VehicleNumber = driver.VehicleNumber,
                    IsAvailable = driver.IsAvailable
                };

                return View(editordervm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Unable to load the edit form.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditDriverVM editdrivervm)
        {
            if (!ModelState.IsValid) return View(editdrivervm);

            try
            {
                var user = await _userManager.GetUserAsync(User);
                var driver = await _driverService.GetDriverByUserIdAsync(user.Id);

                if (driver == null) return NotFound();

                driver.PhoneNumber = editdrivervm.PhoneNumber;
                driver.VehicleNumber = editdrivervm.VehicleNumber;
                driver.IsAvailable = editdrivervm.IsAvailable;

                await _driverService.UpdateDriverAsync(driver);

                TempData["SuccessMessage"] = "Profile updated successfully.";
                return RedirectToAction("Edit");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating the profile.";
                return View(editdrivervm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> AssignedOrders()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return RedirectToAction("Login", "Account");

                var driver = await _driverService.GetDriverByUserIdAsync(user.Id);
                if (driver == null) return NotFound();

                var orders = await _orderService.GetOrdersForDriverAsync(driver.ApplicationUserId);

                return View(orders);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Unable to retrieve assigned orders.";
                return RedirectToAction("Index");
            }
        }


    }
}
