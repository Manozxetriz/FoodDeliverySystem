using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;

namespace BusinessLayer.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _restaurantRepo;

        public RestaurantService(IRestaurantRepository restaurantRepo)
        {
            _restaurantRepo = restaurantRepo;
        }

        public async Task<List<Restaurant>> GetAllRestaurantsAsync()
        {
            return await _restaurantRepo.GetAllAsync();
        }

        public async Task<Restaurant> GetRestaurantByIdAsync(int id)
        {
            return await _restaurantRepo.GetByIdAsync(id);
        }

        public async Task AssignUserToRestaurantAsync(string userId, int restaurantId)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(restaurantId);
            if (restaurant == null)
                throw new Exception("Restaurant not found");

            restaurant.UserId = userId;
            await _restaurantRepo.UpdateAsync(restaurant);
        }

        public async Task CreateRestaurantAsync(Restaurant restaurant)
        {
            if (restaurant == null)
                throw new ArgumentNullException(nameof(restaurant));

            await _restaurantRepo.AddAsync(restaurant);
        }

        
        public async Task UpdateRestaurantAsync(Restaurant restaurant)
        {
            if (restaurant == null)
                throw new ArgumentNullException(nameof(restaurant));

            await _restaurantRepo.UpdateAsync(restaurant);
        }

     
        public async Task DeleteRestaurantAsync(int restaurantId)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(restaurantId);
            if (restaurant == null)
                throw new Exception("Restaurant not found");

            await _restaurantRepo.DeleteAsync(restaurant);
        }
    }
}
