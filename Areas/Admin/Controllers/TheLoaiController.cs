using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class TheLoaiController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public TheLoaiController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Admin/TheLoai
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;
            var query = _unitOfWork.TheLoais.Query().OrderBy(t => t.Id);
            var totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(items);
        }

        // GET: Admin/TheLoai/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/TheLoai/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TheLoai model)
        {
            if (ModelState.IsValid)
            {
                await _unitOfWork.TheLoais.AddAsync(model);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Thêm thể loại thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/TheLoai/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _unitOfWork.TheLoais.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/TheLoai/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TheLoai model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _unitOfWork.TheLoais.Update(model);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Cập nhật thể loại thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/TheLoai/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _unitOfWork.TheLoais.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/TheLoai/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _unitOfWork.TheLoais.GetByIdAsync(id);
            if (item != null)
            {
                var movies = await _unitOfWork.Phims.FindAsync(p => p.TheLoai_Id == id);
                if (movies.Any())
                {
                    TempData["Error"] = "Không thể xóa thể loại này vì đang có phim thuộc thể loại này.";
                    return RedirectToAction(nameof(Index));
                }

                _unitOfWork.TheLoais.Remove(item);
                await _unitOfWork.CompleteAsync();
                TempData["Success"] = "Xóa thể loại thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
