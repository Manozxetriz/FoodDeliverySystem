using Microsoft.AspNetCore.SignalR;

namespace FoodDeliverySystem.Hubs
{
    public class OrderHub : Hub
    {
        public async Task SendOrderStatus(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveOrderStatusUpdate", message);
        }

        public async Task NotifyDriver(string driverUserId, int orderId)
        {
            await Clients.User(driverUserId).SendAsync("ReceiveDriverAssignment", orderId);
        }
    }
}
