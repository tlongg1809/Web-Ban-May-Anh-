using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class NguoiDung
    {
        [Key]
        public int maNguoiDung { get; set; }
        [Required(ErrorMessage = "Chọn vai trò của người dùng")]
        public int maVaiTro { get; set; }
        [Required(ErrorMessage = "Nhập họ tên của người dùng")]
        public string hoTen { get; set; }
        [Required(ErrorMessage = "Nhập email của người dùng")]
        public string email { get; set; }
        [Required(ErrorMessage = "Nhập mật khẩu của người dùng")]
        public string matKhau { get; set; }
        [Required(ErrorMessage = "Nhập số điện thoại của người dùng")]
        public string soDienThoai { get; set; }
        //Địa chỉ có thể bỏ trống
        public string diaChi { get; set; }
        [ValidateNever]
        public VaiTro? VaiTro { get; set; }
        [ValidateNever]
        public ICollection<DonHang>? DonHangs { get; set; }
        [ValidateNever]
        public ICollection<GioHang>? GioHangs { get; set; }
        [ValidateNever]
        public ICollection<DanhGia>? DanhGias { get; set; }
        [ValidateNever]
        public ICollection<YeuThich>? YeuThiches { get; set; }

        // Quan hệ 1-1: một người dùng có một giỏ hàng
        [ValidateNever]
        public GioHang? GioHang { get; set; }
    }
}
