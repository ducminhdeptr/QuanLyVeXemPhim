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
    public class PhimController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PhimController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Admin/Phim
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;
            var query = _unitOfWork.Phims.Query()
                .Include(p => p.TheLoai)
                .OrderByDescending(p => p.Id);
            var totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(items);
        }

        // GET: Admin/Phim/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _unitOfWork.TheLoais.GetAllAsync();
            ViewBag.TheLoaiList = new SelectList(categories, "Id", "TenTheLoai");
            return View();
        }

        // POST: Admin/Phim/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Phim model)
        {
            if (ModelState.IsValid)
            {
                model.NgayTao = DateTime.Now;
                await _unitOfWork.Phims.AddAsync(model);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Thêm phim thành công!";
                return RedirectToAction(nameof(Index));
            }
            var categories = await _unitOfWork.TheLoais.GetAllAsync();
            ViewBag.TheLoaiList = new SelectList(categories, "Id", "TenTheLoai", model.TheLoai_Id);
            return View(model);
        }

        // GET: Admin/Phim/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _unitOfWork.Phims.GetByIdAsync(id);
            if (item == null) return NotFound();

            var categories = await _unitOfWork.TheLoais.GetAllAsync();
            ViewBag.TheLoaiList = new SelectList(categories, "Id", "TenTheLoai", item.TheLoai_Id);
            return View(item);
        }

        // POST: Admin/Phim/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Phim model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _unitOfWork.Phims.Update(model);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Cập nhật phim thành công!";
                return RedirectToAction(nameof(Index));
            }
            var categories = await _unitOfWork.TheLoais.GetAllAsync();
            ViewBag.TheLoaiList = new SelectList(categories, "Id", "TenTheLoai", model.TheLoai_Id);
            return View(model);
        }

        // GET: Admin/Phim/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _unitOfWork.Phims.Query()
                .Include(p => p.TheLoai)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/Phim/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _unitOfWork.Phims.GetByIdAsync(id);
            if (item != null)
            {
                var showtimes = await _unitOfWork.SuatChieus.FindAsync(s => s.Phim_Id == id);
                if (showtimes.Any())
                {
                    TempData["Error"] = "Không thể xóa phim vì đã có lịch chiếu cho phim này.";
                    return RedirectToAction(nameof(Index));
                }

                _unitOfWork.Phims.Remove(item);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Xóa phim thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
