using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.OrderViewModel
{
    public class OrderMessage
    {
        public int OrderId { get; set; }
        public int RestaurantId { get; set; }
        public List<OrderItemInput> Items { get; set; }
        public string Action { get; set; }
    }
}
