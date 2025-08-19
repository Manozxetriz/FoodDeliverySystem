using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.ViewModels.AdminViewModel;

namespace BusinessLayer.Services
{
    public class AdminService : IAdminService
    {

        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

       

        public Task<AdminDashboardMetricsVM> GetDashboardMetricsAsync()
        {
            return _adminRepository.GetDashboardMetricsAsync();
        }

        public async Task GenerateDailyPerformanceReportAsync()
        {
            await _adminRepository.GenerateDailyPerformanceReportAsync();
        }

    }
}
