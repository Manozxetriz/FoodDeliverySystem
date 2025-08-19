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
    public class DriverRepository : IDriverRepository
    {
        private readonly ApplicationDbContext _context;

        public DriverRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Driver> GetDriverByUserIdAsync(string userId)
        {
            return await _context.Drivers
                .Include(d => d.ApplicationUser)
                .FirstOrDefaultAsync(d => d.ApplicationUserId == userId);
        }

        public async Task UpdateDriverAsync(Driver driver)
        {
            _context.Drivers.Update(driver);
            await _context.SaveChangesAsync();
        }

        public async Task<Driver> GetAvailableDriverAsync()
        {
            return await _context.Drivers
                .Where(d => d.IsAvailable)
                .OrderBy(d => Guid.NewGuid()) // randomly select one
                .FirstOrDefaultAsync();
        }


    }
}
