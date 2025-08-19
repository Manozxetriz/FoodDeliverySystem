using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.AppData;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositoriess
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly ApplicationDbContext _context;

        public MenuItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Menuitems>> GetByRestaurantIdAsync(int restaurantId)
        {
            return await _context.Menuitem
                .Where(m => m.RestaurantId == restaurantId)
                .ToListAsync();
        }

        public async Task<Dictionary<int, Menuitems>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await _context.Menuitem
                .Where(m => ids.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id);
        }

        public async Task<Menuitems> GetByIdAsync(int id)
        {
            return await _context.Menuitem.FindAsync(id);
        }

        public async Task AddAsync(Menuitems menuItem)
        {
            await _context.Menuitem.AddAsync(menuItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Menuitems menuItem)
        {
            _context.Menuitem.Update(menuItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var menuItem = await _context.Menuitem.FindAsync(id);
            if (menuItem != null)
            {
                _context.Menuitem.Remove(menuItem);
                await _context.SaveChangesAsync();
            }
        }
    }

}
