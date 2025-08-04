using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class MonAn
    {
        [Key]
        public int MaMA { get; set; }

        [Required]
        public string TenMA { get; set; }

        [Required]
        public decimal Gia { get; set; }

        public string? MoTa { get; set; }

        public string? HinhAnh { get; set; }

        [ForeignKey("DanhMuc")]
        public int MaDM { get; set; }
        public virtual DanhMuc DanhMuc { get; set; }
        public virtual ICollection<DanhGia> DanhSachDanhGia { get; set; }

        public int SoLuotDanhGia { get; set; } = 0;
        public float DiemTrungBinh { get; set; } = 0;

        public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public virtual ICollection<DanhGia> DanhGias { get; set; }
    }
}
