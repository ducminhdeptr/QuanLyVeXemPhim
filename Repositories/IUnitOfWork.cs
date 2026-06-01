using Microsoft.EntityFrameworkCore.Storage;
using CineTicketSystem.Models;
using System;
using System.Threading.Tasks;

namespace CineTicketSystem.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TaiKhoan> TaiKhoans { get; }
        IRepository<TheLoai> TheLoais { get; }
        IRepository<Phim> Phims { get; }
        IRepository<SuatChieu> SuatChieus { get; }
        IRepository<HoaDon> HoaDons { get; }
        IRepository<ChiTietVe> ChiTietVes { get; }

        Task<int> CompleteAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
