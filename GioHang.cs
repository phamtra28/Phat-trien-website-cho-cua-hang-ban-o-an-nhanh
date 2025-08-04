using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class GioHang
    {
        [Key]
        public int MaGH { get; set; }

        [ForeignKey("NguoiDung")]
        public int MaND { get; set; }
        public virtual NguoiDung NguoiDung { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
    }
}
