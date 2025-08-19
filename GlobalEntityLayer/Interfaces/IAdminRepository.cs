using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.ViewModels.AdminViewModel;

namespace GlobalEntityLayer.Interfaces
{
    public interface IAdminRepository
    {
        Task<AdminDashboardMetricsVM> GetDashboardMetricsAsync();
        Task GenerateDailyPerformanceReportAsync();
    }
}
