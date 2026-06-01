using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineTicketSystem.Models
{
    [Table("ChiTietVe")]
    public class ChiTietVe
    {
        [Key]
        public int Id { get; set; }

        [Column("HoaDon_Id")]
        public int HoaDon_Id { get; set; }

        [ForeignKey("HoaDon_Id")]
        public HoaDon? HoaDon { get; set; }

        [Column("SuatChieu_Id")]
        public int SuatChieu_Id { get; set; }

        [ForeignKey("SuatChieu_Id")]
        public SuatChieu? SuatChieu { get; set; }

        [Required]
        [StringLength(10)]
        public string MaGhe { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTien { get; set; }
    }
}
