using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;
using Microsoft.AspNetCore.Identity;

namespace BusinessLayer.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepo;
        private readonly IRestaurantRepository _restaurantRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public MenuItemService(
            IMenuItemRepository menuItemRepo,
            IRestaurantRepository restaurantRepo,
            UserManager<ApplicationUser> userManager)
        {
            _menuItemRepo = menuItemRepo;
            _restaurantRepo = restaurantRepo;
            _userManager = userManager;
        }

        public async Task<List<Menuitems>> GetMenuItemsByRestaurantIdAsync(int restaurantId)
        {
            return await _menuItemRepo.GetByRestaurantIdAsync(restaurantId);
        }

        public async Task<Dictionary<int, Menuitems>> GetMenuItemsByIdsAsync(IEnumerable<int> ids)
        {
            return await _menuItemRepo.GetByIdsAsync(ids);
        }

        public async Task<int> GetRestaurantIdByUserAsync(ClaimsPrincipal user)
        {
            var appUser = await _userManager.GetUserAsync(user);
            if (appUser == null)
                throw new KeyNotFoundException("User not found.");

            var restaurant = await _restaurantRepo.GetByUserIdAsync(appUser.Id);
            if (restaurant == null)
                throw new KeyNotFoundException("Restaurant not assigned to this user.");

            return restaurant.Id;
        }

        public async Task<Menuitems> GetMenuItemByIdAsync(int id)
        {
            return await _menuItemRepo.GetByIdAsync(id);
        }

        public async Task CreateMenuItemAsync(Menuitems menuItem)
        {
            await _menuItemRepo.AddAsync(menuItem);
        }

        public async Task UpdateMenuItemAsync(Menuitems menuItem)
        {
            await _menuItemRepo.UpdateAsync(menuItem);
        }

        public async Task DeleteMenuItemAsync(int id)
        {
            await _menuItemRepo.DeleteAsync(id);
        }
    }
}
