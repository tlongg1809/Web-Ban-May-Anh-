using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class SanPham
    {
        [Key]
        public int maSanPham { get; set; }
        [Required(ErrorMessage = "Chọn thương hiệu của sản phẩm")]
        public int maThuongHieu { get; set; }
        [Required(ErrorMessage = "Chọn danh mục của sản phẩm")]
        public int maDanhMuc { get; set; }
        [Required(ErrorMessage = "Nhập tên của sản phẩm")]
        public string tenSanPham { get; set; }
        [Required(ErrorMessage = "Nhập số lượng của sản phẩm")]
        public int soLuong { get; set; }
        [Required(ErrorMessage = "Nhập giá của sản phẩm")]
        public decimal gia { get; set; }
        //Mô tả sản phẩm có thể để trống
        public string? moTa { get; set; }
        //[Required(ErrorMessage = "Chọn hình ảnh của sản phẩm. Lưu ý: Chọn hình ảnh đúng định dạng!")]
        [ValidateNever]
        public string hinhAnh { get; set; }
        [Required(ErrorMessage = "Chọn trạng thái của sản phẩm")]
        public int trangThai { get; set; }
        [ValidateNever]
        public ThuongHieu? ThuongHieu { get; set; }
        [ValidateNever]
        public DanhMuc? DanhMuc { get; set; }
        [ValidateNever]
        public ICollection<DanhGia> DanhGias { get; set; }
        [ValidateNever]
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        [ValidateNever]
        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; }
        [ValidateNever]
        public ICollection<YeuThich> YeuThiches { get; set; }
    }
}
