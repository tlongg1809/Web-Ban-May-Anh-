using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class ChiTietDonHang
    {
        [Key]
        public int maChiTietDonHang { get; set; }
        public int maDonHang { get; set; }
        public int maSanPham { get; set; }
        public int soLuong { get; set; }
        public decimal thanhTien { get; set; }
        public decimal donGia { get; set; }
        [ValidateNever]
        public DonHang? DonHang { get; set; }
        [ValidateNever]
        public SanPham? SanPham { get; set; }
    }
}
