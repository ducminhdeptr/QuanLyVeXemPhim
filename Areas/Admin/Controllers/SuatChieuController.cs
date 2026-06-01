using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CineTicketSystem.Models;
using CineTicketSystem.Repositories;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;

namespace CineTicketSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SuatChieuController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public SuatChieuController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Admin/SuatChieu
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;
            var query = _unitOfWork.SuatChieus.Query()
                .Include(s => s.Phim)
                .OrderByDescending(s => s.NgayChieu)
                .ThenByDescending(s => s.GioBatDau);
            
            var totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(items);
        }

        // GET: Admin/SuatChieu/Create
        public async Task<IActionResult> Create()
        {
            var movies = await _unitOfWork.Phims.FindAsync(p => p.TrangThai == "Đang chiếu" || p.TrangThai == "Sắp chiếu");
            ViewBag.PhimList = new SelectList(movies, "Id", "TenPhim");
            return View();
        }

        // POST: Admin/SuatChieu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SuatChieu model)
        {
            if (ModelState.IsValid)
            {
                if (await IsOverlappingAsync(model))
                {
                    ModelState.AddModelError(string.Empty, $"Lịch chiếu bị trùng! Phòng '{model.TenPhong}' đã có lịch chiếu khác trong khoảng thời gian này.");
                }
                else
                {
                    await _unitOfWork.SuatChieus.AddAsync(model);
                    await _unitOfWork.CompleteAsync();
                    TempData["Success"] = "Thêm suất chiếu thành công!";
                    return RedirectToAction(nameof(Index));
                }
            }

            var movies = await _unitOfWork.Phims.FindAsync(p => p.TrangThai == "Đang chiếu" || p.TrangThai == "Sắp chiếu");
            ViewBag.PhimList = new SelectList(movies, "Id", "TenPhim", model.Phim_Id);
            return View(model);
        }

        // GET: Admin/SuatChieu/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _unitOfWork.SuatChieus.GetByIdAsync(id);
            if (item == null) return NotFound();

            var movies = await _unitOfWork.Phims.FindAsync(p => p.TrangThai == "Đang chiếu" || p.TrangThai == "Sắp chiếu");
            ViewBag.PhimList = new SelectList(movies, "Id", "TenPhim", item.Phim_Id);
            return View(item);
        }

        // POST: Admin/SuatChieu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SuatChieu model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (await IsOverlappingAsync(model))
                {
                    ModelState.AddModelError(string.Empty, $"Lịch chiếu bị trùng! Phòng '{model.TenPhong}' đã có lịch chiếu khác trong khoảng thời gian này.");
                }
                else
                {
                    _unitOfWork.SuatChieus.Update(model);
                    await _unitOfWork.CompleteAsync();
                    TempData["Success"] = "Cập nhật suất chiếu thành công!";
                    return RedirectToAction(nameof(Index));
                }
            }

            var movies = await _unitOfWork.Phims.FindAsync(p => p.TrangThai == "Đang chiếu" || p.TrangThai == "Sắp chiếu");
            ViewBag.PhimList = new SelectList(movies, "Id", "TenPhim", model.Phim_Id);
            return View(model);
        }

        // GET: Admin/SuatChieu/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _unitOfWork.SuatChieus.Query()
                .Include(s => s.Phim)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/SuatChieu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _unitOfWork.SuatChieus.GetByIdAsync(id);
            if (item != null)
            {
                var tickets = await _unitOfWork.ChiTietVes.FindAsync(c => c.SuatChieu_Id == id);
                if (tickets.Any())
                {
                    TempData["Error"] = "Không thể xóa suất chiếu vì đã có khách hàng đặt vé cho suất chiếu này.";
                    return RedirectToAction(nameof(Index));
                }

                _unitOfWork.SuatChieus.Remove(item);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Xóa suất chiếu thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> IsOverlappingAsync(SuatChieu showtime)
        {
            var movie = await _unitOfWork.Phims.GetByIdAsync(showtime.Phim_Id);
            if (movie == null) return false;

            var sStart = showtime.NgayChieu.ToDateTime(showtime.GioBatDau);
            var sEnd = sStart.AddMinutes(movie.ThoiLuong);

            var existingShowtimes = await _unitOfWork.SuatChieus.Query()
                .Include(s => s.Phim)
                .Where(s => s.TenPhong == showtime.TenPhong 
                         && s.NgayChieu == showtime.NgayChieu 
                         && s.Id != showtime.Id)
                .ToListAsync();

            foreach (var existing in existingShowtimes)
            {
                if (existing.Phim == null) continue;
                
                var eStart = existing.NgayChieu.ToDateTime(existing.GioBatDau);
                var eEnd = eStart.AddMinutes(existing.Phim.ThoiLuong);

                // Check overlap: S_Start < E_End AND E_Start < S_End
                if (sStart < eEnd && eStart < sEnd)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
