using Microsoft.EntityFrameworkCore.Storage;
using CineTicketSystem.Data;
using CineTicketSystem.Models;
using System.Threading.Tasks;

namespace CineTicketSystem.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            TaiKhoans = new Repository<TaiKhoan>(_context);
            TheLoais = new Repository<TheLoai>(_context);
            Phims = new Repository<Phim>(_context);
            SuatChieus = new Repository<SuatChieu>(_context);
            HoaDons = new Repository<HoaDon>(_context);
            ChiTietVes = new Repository<ChiTietVe>(_context);
        }

        public IRepository<TaiKhoan> TaiKhoans { get; }
        public IRepository<TheLoai> TheLoais { get; }
        public IRepository<Phim> Phims { get; }
        public IRepository<SuatChieu> SuatChieus { get; }
        public IRepository<HoaDon> HoaDons { get; }
        public IRepository<ChiTietVe> ChiTietVes { get; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
