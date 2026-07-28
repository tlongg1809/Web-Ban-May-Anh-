using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class ChiTietGioHang
    {
        [Key]
        public int maChiTietGioHang { get; set; }
        public int maGioHang { get; set; }
        public int maSanPham { get; set; }
        public int soLuong { get; set; }
        public decimal donGia { get; set; }
        public decimal thanhTien { get; set; }
        [ValidateNever]
        public GioHang? GioHang { get; set; }
        [ValidateNever]
        public SanPham? SanPham { get; set; }
    }
}
