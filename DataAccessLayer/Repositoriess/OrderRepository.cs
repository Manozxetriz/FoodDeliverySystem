using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.AppData;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models.Enums;
using GlobalEntityLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositoriess
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }
        public async Task<List<Order>> GetOrdersByRestaurantIdAsync(int restaurantId)
        {
            return await _context.Orders
                .Where(o => o.RestaurantId == restaurantId)
                .Include(o => o.OrderItem)
                .Include(o => o.Customer)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                return false;

            if (Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
            {
                order.Status = parsedStatus;
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<Order> GetOpenOrderByRestaurantAndCustomerAsync(int restaurantId, string customerId)
        {
            return await _context.Orders
                .Include(o => o.OrderItem)
                .FirstOrDefaultAsync(o =>
                    o.RestaurantId == restaurantId &&
                    o.CustomerId == customerId &&
                    o.Status == OrderStatus.Placed);
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderItem)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
        public async Task<Order> GetOpenOrderByRestaurantIdAsync(int restaurantId)
        {
            return await _context.Orders
                .Include(o => o.OrderItem)
                .FirstOrDefaultAsync(o => o.RestaurantId == restaurantId && o.Status == OrderStatus.Placed);
        }


        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<OrderItems> GetOrderItemByIdAsync(int orderItemId)
        {
            return await _context.Orderitem.FindAsync(orderItemId);
        }
        public async Task<List<Order>> GetOrdersByCustomerAndRestaurantAsync(string customerId, int restaurantId)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId && o.RestaurantId == restaurantId)
                .Include(o => o.OrderItem) 
                .ToListAsync();
        }
        public async Task<bool> AssignDriverAsync(int orderId, string driverId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.DriverId = driverId;
            order.Status = OrderStatus.OutForDelivery; // enum or string

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status)
        {
            return await _context.Orders
                .Where(o => o.Status == status)
                .Include(o => o.Customer)
                .Include(o => o.Driver)
                .Include(o => o.OrderItem)
                    .ThenInclude(oi => oi.ItemName)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Order>> GetOrdersForDriverAsync(string driverId)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItem)
                   
                .Where(o => o.DriverId == driverId)
                .ToListAsync();
        }

        public void RemoveOrderItem(OrderItems orderItem)
        {
            _context.Orderitem.Remove(orderItem);
        }
    }
}
