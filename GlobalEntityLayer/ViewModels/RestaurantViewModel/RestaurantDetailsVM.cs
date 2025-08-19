using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.RestaurantViewModel
{
    public class RestaurantDetailsVM
    {
        public int RestaurantId { get; set; }

        
        public List<GlobalEntityLayer.Models.Menuitems> MenuItems { get; set; } = new();

        public GlobalEntityLayer.ViewModels.OrderViewModel.OrderDetailsVM? PlacedOrder { get; set; }

        public GlobalEntityLayer.ViewModels.OrderViewModel.CreateOrderVM CreateOrderVM { get; set; } = new();
    }
}
