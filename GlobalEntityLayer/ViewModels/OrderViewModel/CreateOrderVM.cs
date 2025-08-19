using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.OrderViewModel
{
    public class CreateOrderVM
    {

        public int RestaurantId { get; set; }
        public List<OrderItemInput> Items { get; set; } = new();
    }
    public class OrderItemInput
    {
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
    }
}
