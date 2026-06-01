using Microsoft.AspNetCore.Mvc;
using CineTicketSystem.Models;
using CineTicketSystem.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CineTicketSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Booking/GetSeats?suatChieuId=5
        [HttpGet]
        public async Task<IActionResult> GetSeats(int suatChieuId)
        {
            var showtime = await _unitOfWork.SuatChieus.Query()
                .Include(s => s.Phim)
                .FirstOrDefaultAsync(s => s.Id == suatChieuId);
            
            if (showtime == null) return NotFound("Suất chiếu không tồn tại.");

            // Get already booked seats for this showtime
            var bookedSeats = await _unitOfWork.ChiTietVes.FindAsync(c => c.SuatChieu_Id == suatChieuId);
            var bookedSeatCodes = bookedSeats.Select(b => b.MaGhe).ToList();

            return Json(new {
                suatChieuId = showtime.Id,
                giaVe = showtime.GiaVe,
                phong = showtime.TenPhong,
                phimTen = showtime.Phim?.TenPhim,
                ngayChieu = showtime.NgayChieu.ToString("dd/MM/yyyy"),
                gioChieu = showtime.GioBatDau.ToString("HH:mm"),
                bookedSeats = bookedSeatCodes
            });
        }

        // POST: Booking/BookTickets
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookTickets(int suatChieuId, string tenKhachHang, string soDienThoai, string? email, string selectedSeats)
        {
            if (string.IsNullOrEmpty(tenKhachHang) || string.IsNullOrEmpty(soDienThoai) || string.IsNullOrEmpty(selectedSeats))
            {
                TempData["Error"] = "Vui lòng điền đầy đủ thông tin khách hàng và chọn ghế.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            var showtime = await _unitOfWork.SuatChieus.GetByIdAsync(suatChieuId);
            if (showtime == null)
            {
                TempData["Error"] = "Suất chiếu không tồn tại.";
                return RedirectToAction("Index", "Home");
            }

            var seatList = selectedSeats.Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            if (!seatList.Any())
            {
                TempData["Error"] = "Bạn chưa chọn ghế nào.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/");
            }

            // Start transaction
            using (var transaction = await _unitOfWork.BeginTransactionAsync())
            {
                try
                {
                    // Double booking check: verify if any seat in the selection has already been booked for this showtime
                    var alreadyBooked = await _unitOfWork.ChiTietVes.FindAsync(c => 
                        c.SuatChieu_Id == suatChieuId && seatList.Contains(c.MaGhe));

                    if (alreadyBooked.Any())
                    {
                        var dupSeats = string.Join(", ", alreadyBooked.Select(b => b.MaGhe));
                        TempData["Error"] = $"Ghế sau đã được đặt bởi người khác: {dupSeats}. Vui lòng chọn ghế khác.";
                        await transaction.RollbackAsync();
                        return Redirect(Request.Headers["Referer"].ToString() ?? "/");
                    }

                    // Create HoaDon
                    decimal totalAmount = seatList.Count * showtime.GiaVe;
                    var hoaDon = new HoaDon
                    {
                        TenKhachHang = tenKhachHang,
                        SoDienThoai = soDienThoai,
                        Email = email,
                        TongTien = totalAmount,
                        TrangThai = "Đã thanh toán", // Mark as paid for simulated instant booking
                        NgayDat = DateTime.Now
                    };

                    await _unitOfWork.HoaDons.AddAsync(hoaDon);
                    await _unitOfWork.CompleteAsync(); // Save to get the HoaDon ID

                    // Create ChiTietVe for each seat
                    var tickets = new List<ChiTietVe>();
                    foreach (var seat in seatList)
                    {
                        var ticket = new ChiTietVe
                        {
                            HoaDon_Id = hoaDon.Id,
                            SuatChieu_Id = suatChieuId,
                            MaGhe = seat,
                            GiaTien = showtime.GiaVe
                        };
                        tickets.Add(ticket);
                    }

                    await _unitOfWork.ChiTietVes.AddRangeAsync(tickets);
                    await _unitOfWork.CompleteAsync();

                    // Commit Transaction
                    await transaction.CommitAsync();

                    TempData["Success"] = $"Đặt vé thành công! Mã hóa đơn của bạn: #{hoaDon.Id}.";
                    return RedirectToAction("BookingSuccess", new { id = hoaDon.Id });
                }
                catch (Exception ex)
                {
                    // Rollback on any failure
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Đã xảy ra lỗi trong quá trình đặt vé: " + ex.Message;
                    return Redirect(Request.Headers["Referer"].ToString() ?? "/");
                }
            }
        }

        // GET: Booking/BookingSuccess/5
        [HttpGet]
        public async Task<IActionResult> BookingSuccess(int id)
        {
            var hoaDon = await _unitOfWork.HoaDons.Query()
                .Include(h => h.ChiTietVes)
                    .ThenInclude(t => t.SuatChieu)
                        .ThenInclude(s => s!.Phim)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hoaDon == null) return NotFound("Hóa đơn không tồn tại.");
            return View(hoaDon);
        }
    }
}
