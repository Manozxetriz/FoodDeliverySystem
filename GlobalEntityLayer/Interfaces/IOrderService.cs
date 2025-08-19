using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

using GlobalEntityLayer.Models;
using GlobalEntityLayer.Models.Enums;
using GlobalEntityLayer.ViewModels.OrderViewModel;

namespace GlobalEntityLayer.Interfaces
{
    public interface IOrderService
    {
        Task<(bool Success, string ErrorMessage, int OrderId)> PlaceOrderAsync(CreateOrderVM vm, ClaimsPrincipal user);


        Task<Order> GetOrderByIdAsync(int orderId);
        Task<OrderDetailsVM> GetOrderDetailsAsync(int orderId);
        Task<List<Order>> GetOrdersByRestaurantIdAsync(int restaurantId);
        Task<bool> DeleteOrderItemAsync(int orderItemId);
        Task<int?> GetRestaurantIdByOrderIdAsync(int orderId);
        Task<bool> UpdateOrderStatus(int orderId, string status);
        Task<List<Order>> GetOrdersByCustomerAndRestaurantAsync(ClaimsPrincipal user, int restaurantId);
        Task<bool> MarkAsAccepted(int orderId);
        Task<bool> MarkAsRejected(int orderId);
        Task<bool> AssignDriverAsync(int orderId, string driverId);

        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);
        Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status);

        Task<List<Order>> GetOrdersForDriverAsync(string driverId);

    }
}
