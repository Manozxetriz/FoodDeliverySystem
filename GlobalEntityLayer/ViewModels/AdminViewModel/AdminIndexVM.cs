using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.ViewModels.AdminViewModel
{
    public class AdminIndexVM
    {
        public List<ApplicationUser> RestaurantUsers { get; set; }
        public List<Restaurant> Restaurants { get; set; }
        public List<Driver> Drivers { get; set; }
        public AdminDashboardMetricsVM Metrics { get; set; }
    }
}
