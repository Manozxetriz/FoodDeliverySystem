using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;
using GlobalEntityLayer.Models.Enums;

namespace GlobalEntityLayer.Interfaces
{
    public interface IOrderRepository
    {
        Task AddOrderAsync(Order order);
        Task<Order> GetOrderByIdAsync(int orderId);
        Task SaveChangesAsync();
        Task<List<Order>> GetOrdersByRestaurantIdAsync(int restaurantId);
        Task<Order> GetOpenOrderByRestaurantIdAsync(int restaurantId);
        Task<OrderItems> GetOrderItemByIdAsync(int orderItemId);
        void RemoveOrderItem(OrderItems orderItem);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);

        Task<Order> GetOpenOrderByRestaurantAndCustomerAsync(int restaurantId, string customerId);
        Task<List<Order>> GetOrdersByCustomerAndRestaurantAsync(string customerId, int restaurantId);

        Task<bool> AssignDriverAsync(int orderId, string driverId);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);
        Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status);
        Task<List<Order>> GetOrdersForDriverAsync(string driverId);

    }
}
