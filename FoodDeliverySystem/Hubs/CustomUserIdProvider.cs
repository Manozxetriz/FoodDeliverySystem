using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;

namespace FoodDeliverySystem.Hubs
{
    public class CustomUserIdProvider :IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
