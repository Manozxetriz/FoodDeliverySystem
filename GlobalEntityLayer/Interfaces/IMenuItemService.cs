using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.Interfaces
{
    public interface IMenuItemService
    {
        Task<List<Menuitems>> GetMenuItemsByRestaurantIdAsync(int restaurantId);
        Task<Dictionary<int, Menuitems>> GetMenuItemsByIdsAsync(IEnumerable<int> ids);
        Task<int> GetRestaurantIdByUserAsync(ClaimsPrincipal user);
        Task<Menuitems> GetMenuItemByIdAsync(int id);
        Task CreateMenuItemAsync(Menuitems menuItem);
        Task UpdateMenuItemAsync(Menuitems menuItem);
        Task DeleteMenuItemAsync(int id);
    }
}
