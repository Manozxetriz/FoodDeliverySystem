using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.Interfaces
{
    public interface IDriverManagementRepository
    {

        Task CreateDriverAsync(Driver driver);
        Task<Driver> GetDriverByIdAsync(int id);
        Task DeleteDriverAsync(Driver driver);
        Task<List<Driver>> GetAllDriversAsync();
    }
}
