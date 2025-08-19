using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.ViewModels.DriverVM
{
    public class DriverDetailsVM
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string VehicleNumber { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime RegisteredAt { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}
