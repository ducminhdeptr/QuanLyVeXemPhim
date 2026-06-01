using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CineTicketSystem.Repositories;
using CineTicketSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CineTicketSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: Home
        public async Task<IActionResult> Index(int? theLoaiId, DateTime? ngayChieu)
        {
            // List of genres for filter
            var genres = await _unitOfWork.TheLoais.GetAllAsync();
            ViewBag.TheLoaiList = new SelectList(genres, "Id", "TenTheLoai", theLoaiId);

            // Fetch query (show movies that are 'Đang chiếu' or 'Sắp chiếu')
            var query = _unitOfWork.Phims.Query()
                .Include(p => p.TheLoai)
                .AsQueryable();

            // Filter by Genre
            if (theLoaiId.HasValue)
            {
                query = query.Where(p => p.TheLoai_Id == theLoaiId.Value);
            }

            // Filter by Date
            if (ngayChieu.HasValue)
            {
                var dateOnly = DateOnly.FromDateTime(ngayChieu.Value);
                // Get movie IDs that have showtimes on this date
                var movieIdsWithShowtimes = await _unitOfWork.SuatChieus.Query()
                    .Where(s => s.NgayChieu == dateOnly)
                    .Select(s => s.Phim_Id)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(p => movieIdsWithShowtimes.Contains(p.Id));
            }

            var movies = await query.ToListAsync();
            ViewBag.SelectedDate = ngayChieu?.ToString("yyyy-MM-dd");

            return View(movies);
        }

        // GET: Home/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _unitOfWork.Phims.Query()
                .Include(p => p.TheLoai)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (movie == null) return NotFound();

            // Fetch showtimes for this movie
            var showtimes = await _unitOfWork.SuatChieus.Query()
                .Where(s => s.Phim_Id == id)
                .OrderBy(s => s.NgayChieu)
                .ThenBy(s => s.GioBatDau)
                .ToListAsync();

            ViewBag.Showtimes = showtimes;

            return View(movie);
        }
    }
}
