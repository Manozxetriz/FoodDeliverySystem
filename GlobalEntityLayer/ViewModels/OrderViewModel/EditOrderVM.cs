using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models.Enums;

namespace GlobalEntityLayer.ViewModels.OrderViewModel
{
    public class EditOrderVM
    {
        public int OrderId { get; set; }
        public int RestaurantId { get; set; }

        public OrderStatus Status { get; set; }

        public List<OrderItemEdit> Items { get; set; } = new();

    }
    public class OrderItemEdit
    {
        public int OrderItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

}
