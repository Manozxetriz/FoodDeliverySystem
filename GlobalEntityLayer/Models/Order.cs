using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models.Enums;

namespace GlobalEntityLayer.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }

        public Restaurant Restaurant { get; set; }

        public string CustomerId { get; set; }
        public ApplicationUser Customer { get; set; }

        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }

        public string? DriverId { get; set; }
        public ApplicationUser? Driver { get; set; }


        public ICollection<OrderItems> OrderItem { get; set; }
    }
}

