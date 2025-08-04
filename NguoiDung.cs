using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaND { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string MatKhau { get; set; }

        [StringLength(20)]
        public string? SoDienThoai { get; set; }

        [StringLength(255)]
        public string? DiaChi { get; set; }

        [Required]
        public string VaiTro { get; set; } = "Khach";

        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        // Quan hệ
        public virtual ICollection<GioHang> GioHangs { get; set; }
        public virtual ICollection<DonHang> DonHangs { get; set; }
        public virtual ICollection<DanhGia> DanhGias { get; set; }
    }
}
