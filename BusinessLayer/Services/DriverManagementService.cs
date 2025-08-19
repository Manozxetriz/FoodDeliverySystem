using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;

namespace BusinessLayer.Services
{
    public class DriverManagementService : IDriverManagementService
    {
        private readonly IDriverManagementRepository _driverManageRepo;

        public DriverManagementService(IDriverManagementRepository driverManageRepo)
        {
            _driverManageRepo = driverManageRepo;
        }

        public Task CreateDriverAsync(Driver driver) => _driverManageRepo.CreateDriverAsync(driver);

        public Task<Driver> GetDriverByIdAsync(int id) => _driverManageRepo.GetDriverByIdAsync(id);

        public Task DeleteDriverAsync(Driver driver) => _driverManageRepo.DeleteDriverAsync(driver);

        public Task<List<Driver>> GetAllDriversAsync() => _driverManageRepo.GetAllDriversAsync();
    }
}
