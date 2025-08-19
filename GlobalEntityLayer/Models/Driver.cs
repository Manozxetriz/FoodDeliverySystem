using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.Models
{
    public class Driver
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public string ApplicationUserId { get; set; } 
        public ApplicationUser ApplicationUser { get; set; }

        public string PhoneNumber { get; set; }

        public string VehicleNumber { get; set; }
       


        public bool IsAvailable { get; set; }       
      

        public ICollection<Order> AssignedOrders { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
