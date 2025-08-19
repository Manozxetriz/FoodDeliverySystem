using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models.Enums;
using GlobalEntityLayer.Models;
using GlobalEntityLayer.ViewModels.OrderViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Repositoriess;

namespace BusinessLayer.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IMenuItemService _menuItemService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDriverRepository _driverRepo;

        public OrderService(IOrderRepository orderRepo, IMenuItemService menuItemService, UserManager<ApplicationUser> userManager, IDriverRepository driverRepo)
        {
            _orderRepo = orderRepo;
            _menuItemService = menuItemService;
            _userManager = userManager;
            _driverRepo = driverRepo;
        }

        public async Task<(bool Success, string ErrorMessage, int OrderId)> PlaceOrderAsync(CreateOrderVM vm, ClaimsPrincipal user)
        {
            var selectedItems = vm.Items.Where(i => i.Quantity > 0).ToList();
            if (!selectedItems.Any())
                return (false, "Please select at least one item.", 0);

            var menuItemIds = selectedItems.Select(i => i.MenuItemId).ToList();
            var menuItemsFromDb = await _menuItemService.GetMenuItemsByIdsAsync(menuItemIds);

            var customerId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(customerId))
                return (false, "User not authenticated.", 0);

           
            var newOrder = new Order
            {
                RestaurantId = vm.RestaurantId,
                CustomerId = customerId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Placed,
                OrderItem = new List<OrderItems>(),
                TotalAmount = 0
            };

            decimal total = 0;

            foreach (var item in selectedItems)
            {
                if (!menuItemsFromDb.TryGetValue(item.MenuItemId, out var menuItem))
                    return (false, $"Menu item with ID {item.MenuItemId} not found.", 0);

                newOrder.OrderItem.Add(new OrderItems
                {
                    MenuItemId = item.MenuItemId,
                    ItemName = menuItem.Name,
                    Price = menuItem.Price,
                    Quantity = item.Quantity
                });

                total += menuItem.Price * item.Quantity;
            }

            if (total < 10)
                return (false, "Minimum order amount is $10.", 0);

            newOrder.TotalAmount = total;
            await _orderRepo.AddOrderAsync(newOrder);
            await _orderRepo.SaveChangesAsync();

            return (true, string.Empty, newOrder.Id);
        }

        public async Task<List<Order>> GetOrdersByCustomerAndRestaurantAsync(ClaimsPrincipal user, int restaurantId)
        {
            var appUser = await _userManager.GetUserAsync(user);
            return await _orderRepo.GetOrdersByCustomerAndRestaurantAsync(appUser.Id, restaurantId);
        }

        public async Task<bool> MarkAsAccepted(int orderId)
        {
            return await _orderRepo.UpdateOrderStatusAsync(orderId, "Preparing");
        }

        public async Task<bool> MarkAsRejected(int orderId)
        {
            return await _orderRepo.UpdateOrderStatusAsync(orderId, "Rejected");
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _orderRepo.GetOrderByIdAsync(orderId);
        }
        public async Task<List<Order>> GetOrdersByRestaurantIdAsync(int restaurantId)
        {
            return await _orderRepo.GetOrdersByRestaurantIdAsync(restaurantId);
        }

        public async Task<bool> UpdateOrderStatus(int orderId, string status)
        {
            return await _orderRepo.UpdateOrderStatusAsync(orderId, status);
        }
        public async Task<OrderDetailsVM> GetOrderDetailsAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderByIdAsync(orderId);
            if (order == null)
                return null;

            return new OrderDetailsVM
            {
                OrderId = order.Id,
                CreatedAt = order.CreatedAt,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                Items = order.OrderItem.Select(oi => new OrderItemDetails
                {
                    OrderItemId = oi.Id,
                    ItemName = oi.ItemName,
                    Price = oi.Price,
                    Quantity = oi.Quantity
                }).ToList()
            };
        }
        public async Task<bool> AssignDriverAsync(int orderId, string driverId)
        {
            // Directly assign driver and update order status
            var result = await _orderRepo.AssignDriverAsync(orderId, driverId);

            if (result)
            {
                var driver = await _driverRepo.GetDriverByUserIdAsync(driverId); // use existing method
                if (driver != null)
                {
                    driver.IsAvailable = false;
                    await _driverRepo.UpdateDriverAsync(driver);
                }
            }

            return result;
        }



        public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status)
        {
            return await _orderRepo.GetOrdersByStatusAsync(status);
        }


        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            return await _orderRepo.UpdateOrderStatusAsync(orderId, newStatus);
        }
        public async Task<int?> GetRestaurantIdByOrderIdAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderByIdAsync(orderId);
            return order?.RestaurantId;
        }
        public async Task<List<Order>> GetOrdersForDriverAsync(string driverId)
        {
            return await _orderRepo.GetOrdersForDriverAsync(driverId);
        }

        public async Task<bool> DeleteOrderItemAsync(int orderItemId)
        {
            var orderItem = await _orderRepo.GetOrderItemByIdAsync(orderItemId);
            if (orderItem == null) return false;

       
            _orderRepo.RemoveOrderItem(orderItem);

  
            var order = await _orderRepo.GetOrderByIdAsync(orderItem.OrderId);
            if (order != null)
            {
                order.TotalAmount = order.OrderItem.Sum(oi => oi.Price * oi.Quantity);
            }

            await _orderRepo.SaveChangesAsync();
            return true;
        }
    }
}
