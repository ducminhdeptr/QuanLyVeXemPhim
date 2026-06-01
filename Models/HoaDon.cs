using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineTicketSystem.Models
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string TenKhachHang { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string SoDienThoai { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Email { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } = "Chờ thanh toán"; // 'Chờ thanh toán', 'Đã thanh toán', 'Đã hủy'

        public DateTime NgayDat { get; set; } = DateTime.Now;

        public ICollection<ChiTietVe> ChiTietVes { get; set; } = new List<ChiTietVe>();
    }
}
