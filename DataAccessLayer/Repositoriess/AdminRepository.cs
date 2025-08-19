using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.AppData;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models.Enums;
using GlobalEntityLayer.ViewModels.AdminViewModel;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositoriess
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;
        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<AdminDashboardMetricsVM> GetDashboardMetricsAsync()
        {
            var totalOrders = await _context.Orders.CountAsync();
            var acceptedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Ready || o.Status == OrderStatus.OutForDelivery);
            var rejectedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Rejected);
            var deliveredOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Delivered);

            var processedOrders = acceptedOrders + rejectedOrders;
            double acceptanceRate = processedOrders == 0 ? 0 : ((double)acceptedOrders / processedOrders) * 100;

            return new AdminDashboardMetricsVM
            {
                TotalOrders = totalOrders,
                AcceptedOrders = acceptedOrders,
                RejectedOrders = rejectedOrders,
                DeliveredOrders = deliveredOrders,
                AcceptanceRate = Math.Round(acceptanceRate, 2)
            };
        }
        public async Task GenerateDailyPerformanceReportAsync()
        {
            var report = await GetDashboardMetricsAsync();

           
            Console.WriteLine($"Daily Report: TotalOrders={report.TotalOrders}, AcceptanceRate={report.AcceptanceRate}%");

            
        }



    }
}
