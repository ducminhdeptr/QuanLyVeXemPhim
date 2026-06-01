using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineTicketSystem.Models
{
    [Table("SuatChieu")]
    public class SuatChieu
    {
        [Key]
        public int Id { get; set; }

        [Column("Phim_Id")]
        public int Phim_Id { get; set; }

        [ForeignKey("Phim_Id")]
        public Phim? Phim { get; set; }

        [Required]
        [StringLength(50)]
        public string TenPhong { get; set; } = string.Empty;

        [Required]
        public DateOnly NgayChieu { get; set; }

        [Required]
        public TimeOnly GioBatDau { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaVe { get; set; }

        public ICollection<ChiTietVe> ChiTietVes { get; set; } = new List<ChiTietVe>();
    }
}
