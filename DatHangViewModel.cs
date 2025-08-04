using System.ComponentModel.DataAnnotations;

namespace WebDoAnNhanh.ViewModels
{
    public class DatHangViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string DiaChiGiao { get; set; }
    }
}
