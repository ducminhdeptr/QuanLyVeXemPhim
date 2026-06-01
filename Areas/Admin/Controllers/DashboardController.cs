using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CineTicketSystem.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CineTicketSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // Today's date is June 1, 2026 in our system context (as per additional metadata)
            var today = new DateTime(2026, 6, 1);
            var currentMonth = today.Month;
            var currentYear = today.Year;

            // Total revenue for current month (June 2026)
            var currentMonthRevenue = await _unitOfWork.HoaDons.Query()
                .Where(h => h.TrangThai == "Đã thanh toán" 
                         && h.NgayDat.Month == currentMonth 
                         && h.NgayDat.Year == currentYear)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0;

            // Compute revenues for the last 3 months
            // Month -1: May 2026
            var m1Date = today.AddMonths(-1);
            var m1Revenue = await _unitOfWork.HoaDons.Query()
                .Where(h => h.TrangThai == "Đã thanh toán" 
                         && h.NgayDat.Month == m1Date.Month 
                         && h.NgayDat.Year == m1Date.Year)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0;

            // Month -2: April 2026
            var m2Date = today.AddMonths(-2);
            var m2Revenue = await _unitOfWork.HoaDons.Query()
                .Where(h => h.TrangThai == "Đã thanh toán" 
                         && h.NgayDat.Month == m2Date.Month 
                         && h.NgayDat.Year == m2Date.Year)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0;

            // Month -3: March 2026
            var m3Date = today.AddMonths(-3);
            var m3Revenue = await _unitOfWork.HoaDons.Query()
                .Where(h => h.TrangThai == "Đã thanh toán" 
                         && h.NgayDat.Month == m3Date.Month 
                         && h.NgayDat.Year == m3Date.Year)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0;

            // Calculate growth rates
            double g1 = m3Revenue > 0 ? (double)(m2Revenue - m3Revenue) / (double)m3Revenue : 0;
            double g2 = m2Revenue > 0 ? (double)(m1Revenue - m2Revenue) / (double)m2Revenue : 0;
            double g3 = m1Revenue > 0 ? (double)(currentMonthRevenue - m1Revenue) / (double)m1Revenue : 0;

            // Average growth rate
            double avgGrowth = (g1 + g2 + g3) / 3.0;

            // Prediction for next month (July 2026)
            decimal predictedRevenue = currentMonthRevenue * (decimal)(1.0 + avgGrowth);
            decimal predictedChange = predictedRevenue - currentMonthRevenue;
            double growthPercent = avgGrowth * 100.0;

            // Extra metrics for stats cards
            var totalTicketsSold = await _unitOfWork.ChiTietVes.Query().CountAsync();
            var totalMovies = await _unitOfWork.Phims.Query().CountAsync();
            var totalOrders = await _unitOfWork.HoaDons.Query().CountAsync();

            // Pass data to View
            ViewBag.CurrentMonthRevenue = currentMonthRevenue;
            ViewBag.M1Revenue = m1Revenue;
            ViewBag.M2Revenue = m2Revenue;
            ViewBag.M3Revenue = m3Revenue;
            
            ViewBag.M1Name = m1Date.ToString("MM/yyyy");
            ViewBag.M2Name = m2Date.ToString("MM/yyyy");
            ViewBag.M3Name = m3Date.ToString("MM/yyyy");
            ViewBag.CurrentMonthName = today.ToString("MM/yyyy");

            ViewBag.PredictedRevenue = predictedRevenue;
            ViewBag.PredictedChange = predictedChange;
            ViewBag.GrowthPercent = growthPercent;

            ViewBag.TotalTickets = totalTicketsSold;
            ViewBag.TotalMovies = totalMovies;
            ViewBag.TotalOrders = totalOrders;

            // Pass chart data (last 4 months revenue)
            ViewBag.ChartLabels = new string[] { m3Date.ToString("MM/yyyy"), m2Date.ToString("MM/yyyy"), m1Date.ToString("MM/yyyy"), today.ToString("MM/yyyy") };
            ViewBag.ChartData = new decimal[] { m3Revenue, m2Revenue, m1Revenue, currentMonthRevenue };

            return View();
        }
    }
}
