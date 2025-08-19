using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Models;

namespace GlobalEntityLayer.ViewModels.OrderViewModel
{
    public class GroupedOrderVM
    {

        public ApplicationUser Customer { get; set; }
        public List<Order> Orders { get; set; }
    }
}
