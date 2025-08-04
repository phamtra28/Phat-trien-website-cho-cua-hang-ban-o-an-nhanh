using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class ChiTietGioHang
    {
        [Key, Column(Order = 0)]
        public int MaGH { get; set; }

        [Key, Column(Order = 1)]
        public int MaMA { get; set; }

        public int SoLuong { get; set; }

        [ForeignKey("MaGH")]
        public virtual GioHang GioHang { get; set; }

        [ForeignKey("MaMA")]
        public virtual MonAn MonAn { get; set; }
    }
}
