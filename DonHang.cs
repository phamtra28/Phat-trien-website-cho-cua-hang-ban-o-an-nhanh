using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class DonHang
    {
        [Key]
        public int MaDH { get; set; }

        [ForeignKey("NguoiDung")]
        public int MaND { get; set; }
        public virtual NguoiDung NguoiDung { get; set; }

        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Required]
        public string TrangThai { get; set; }

        [Required]
        public decimal TongTien { get; set; }

        [Required]
        public string DiaChiGiao { get; set; }

        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}
