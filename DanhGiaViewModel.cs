using System.ComponentModel.DataAnnotations;

namespace WebDoAnNhanh.ViewModels
{
    public class DanhGiaViewModel
    {
        public int MaMA { get; set; }

        [Required(ErrorMessage = "Chọn số sao")]
        [Range(1, 5)]
        public int SoSao { get; set; }

        public string? BinhLuan { get; set; }
    }
}
