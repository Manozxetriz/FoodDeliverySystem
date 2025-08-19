using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Repositoriess;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;

namespace BusinessLayer.Services
{
    public class DriverService : IDriverService
    {

        private readonly IDriverRepository _driverRepo;

        public DriverService(IDriverRepository driverRepo)
        {
            _driverRepo = driverRepo;
        }
        public async Task<Driver> GetDriverByUserIdAsync(string userId)
        {
            return await _driverRepo.GetDriverByUserIdAsync(userId);
        }

        public async Task UpdateDriverAsync(Driver driver)
        {
            await _driverRepo.UpdateDriverAsync(driver);
        }
        public async Task<Driver> GetAvailableDriverAsync()
        {
            return await _driverRepo.GetAvailableDriverAsync();
        }

    }
}
