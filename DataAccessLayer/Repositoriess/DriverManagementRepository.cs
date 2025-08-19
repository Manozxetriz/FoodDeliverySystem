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
    public class DriverManagementRepository : IDriverManagementRepository

    {

        private readonly ApplicationDbContext _context;

        public DriverManagementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateDriverAsync(Driver driver)
        {
            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();
        }

        public async Task<Driver> GetDriverByIdAsync(int id)
        {
            return await _context.Drivers.FindAsync(id);
        }

        public async Task DeleteDriverAsync(Driver driver)
        {
            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Driver>> GetAllDriversAsync()
        {
            return await _context.Drivers.Include(d => d.ApplicationUser).ToListAsync();
        }
    }
}
