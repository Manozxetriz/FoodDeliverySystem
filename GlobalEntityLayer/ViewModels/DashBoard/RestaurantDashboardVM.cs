using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;
using GlobalEntityLayer.ViewModels.OrderViewModel;

namespace GlobalEntityLayer.ViewModels.DashBoard
{
    public class RestaurantDashboardVM
    {
        public List<Menuitems> MenuItem { get; set; }
        public List<Order> Orders { get; set; }

        public List<GroupedOrderVM> GroupedOrders { get; set; }
    }
}
