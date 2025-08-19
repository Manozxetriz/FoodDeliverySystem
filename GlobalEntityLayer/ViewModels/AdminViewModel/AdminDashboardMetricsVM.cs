using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.ViewModels.AdminViewModel
{
    public class AdminDashboardMetricsVM
    {
        public int TotalOrders { get; set; }
        public int AcceptedOrders { get; set; }
        public int RejectedOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public double AcceptanceRate { get; set; }
    }
}
