using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class DanhGia
    {
        [Key]
        public int MaDG { get; set; }

        [Required]
        public int MaMA { get; set; }

        [ForeignKey("MaMA")]
        public virtual MonAn MonAn { get; set; }

        [Required]
        public int MaND { get; set; }

        [ForeignKey("MaND")]
        public virtual NguoiDung NguoiDung { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5.")]
        public int SoSao { get; set; }

        public string? BinhLuan { get; set; }

        public DateTime NgayDG { get; set; } = DateTime.Now;
    }
}
