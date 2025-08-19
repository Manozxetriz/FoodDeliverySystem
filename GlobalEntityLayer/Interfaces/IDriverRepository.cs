using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.Interfaces
{
    public interface IDriverRepository
    {
        Task<Driver> GetDriverByUserIdAsync(string userId);
        Task UpdateDriverAsync(Driver driver);
        Task<Driver> GetAvailableDriverAsync();

    }
}
