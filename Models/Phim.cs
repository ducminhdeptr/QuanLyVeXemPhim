using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineTicketSystem.Models
{
    [Table("Phim")]
    public class Phim
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string TenPhim { get; set; } = string.Empty;

        [Required]
        public int ThoiLuong { get; set; }

        public string? MoTa { get; set; }

        public string? HinhAnh { get; set; }

        [Column("TheLoai_Id")]
        public int TheLoai_Id { get; set; }

        [ForeignKey("TheLoai_Id")]
        public TheLoai? TheLoai { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } = "Sắp chiếu"; // 'Đang chiếu', 'Sắp chiếu'

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public ICollection<SuatChieu> SuatChieus { get; set; } = new List<SuatChieu>();
    }
}
