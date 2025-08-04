using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAnNhanh.Models
{
    public class ChiTietDonHang
    {
        [Key, Column(Order = 0)]
        public int MaDH { get; set; }

        [Key, Column(Order = 1)]
        public int MaMA { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        [ForeignKey("MaDH")]
        public virtual DonHang DonHang { get; set; }

        [ForeignKey("MaMA")]
        public virtual MonAn MonAn { get; set; }
    }
}
