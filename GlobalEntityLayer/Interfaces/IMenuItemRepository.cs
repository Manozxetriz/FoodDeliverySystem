using System.Collections.Generic;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.Interfaces
{
    public interface IMenuItemRepository
    {
        Task<List<Menuitems>> GetByRestaurantIdAsync(int restaurantId);
        Task<Dictionary<int, Menuitems>> GetByIdsAsync(IEnumerable<int> ids);
        Task<Menuitems> GetByIdAsync(int id);
        Task AddAsync(Menuitems menuItem);
        Task UpdateAsync(Menuitems menuItem);
        Task DeleteAsync(int id);
    }
}
