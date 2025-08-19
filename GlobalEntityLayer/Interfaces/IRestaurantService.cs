using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.Interfaces
{
    public interface IRestaurantService
    {
        Task<List<Restaurant>> GetAllRestaurantsAsync();
        Task<Restaurant> GetRestaurantByIdAsync(int id);
        Task AssignUserToRestaurantAsync(string userId, int restaurantId);
        Task CreateRestaurantAsync(Restaurant restaurant); 
        Task UpdateRestaurantAsync(Restaurant restaurant); 
        Task DeleteRestaurantAsync(int restaurantId);
    }
}
