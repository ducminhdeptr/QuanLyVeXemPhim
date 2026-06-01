using Microsoft.EntityFrameworkCore;
using CineTicketSystem.Models;

namespace CineTicketSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<TheLoai> TheLoais { get; set; }
        public DbSet<Phim> Phims { get; set; }
        public DbSet<SuatChieu> SuatChieus { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietVe> ChiTietVes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Unique Constraint on ChiTietVe(SuatChieu_Id, MaGhe)
            modelBuilder.Entity<ChiTietVe>()
                .HasIndex(c => new { c.SuatChieu_Id, c.MaGhe })
                .HasDatabaseName("UQ_SuatChieu_MaGhe")
                .IsUnique();

            // Configure relationships
            modelBuilder.Entity<Phim>()
                .HasOne(p => p.TheLoai)
                .WithMany(t => t.Phims)
                .HasForeignKey(p => p.TheLoai_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SuatChieu>()
                .HasOne(s => s.Phim)
                .WithMany(p => p.SuatChieus)
                .HasForeignKey(s => s.Phim_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietVe>()
                .HasOne(c => c.HoaDon)
                .WithMany(h => h.ChiTietVes)
                .HasForeignKey(c => c.HoaDon_Id)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietVe>()
                .HasOne(c => c.SuatChieu)
                .WithMany(s => s.ChiTietVes)
                .HasForeignKey(c => c.SuatChieu_Id)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
