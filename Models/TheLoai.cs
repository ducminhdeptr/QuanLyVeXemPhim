using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineTicketSystem.Models
{
    [Table("TheLoai")]
    public class TheLoai
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenTheLoai { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Phim> Phims { get; set; } = new List<Phim>();
    }
}
