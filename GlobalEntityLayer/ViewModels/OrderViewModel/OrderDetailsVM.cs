using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models.Enums;

namespace GlobalEntityLayer.ViewModels.OrderViewModel
{
    public class OrderDetailsVM
    {
        public int OrderId { get; set; }
        public string CustomerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDetails> Items { get; set; }


    }

    public class OrderItemDetails
    {
        public int OrderItemId { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
    }
}
