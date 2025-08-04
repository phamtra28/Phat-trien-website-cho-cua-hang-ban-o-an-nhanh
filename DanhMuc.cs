using System.ComponentModel.DataAnnotations;

namespace WebDoAnNhanh.Models
{
    public class DanhMuc
    {
        [Key]
        public int MaDM { get; set; }

        [Required]
        public string TenDM { get; set; }

        public string? MoTa { get; set; }

        public virtual ICollection<MonAn> MonAns { get; set; }
    }
}
