using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class DonHang
    {
        [Key]
        public int maDonHang { get; set; }
        public int maNguoiDung { get; set; }
        public decimal tongTien { get; set; }
        public string diaChi { get; set; }
        public string soDienThoai { get; set; }
        public int trangThai { get; set; }
        public DateTime ngayDat { get; set; }
        [ValidateNever]
        public NguoiDung? NguoiDung { get; set; }
        [ValidateNever]
        public ThanhToan? ThanhToan { get; set; }
        [ValidateNever]
        public ICollection<ChiTietDonHang>? ChiTietDonHangs { get; set; }
        [ValidateNever]
        public ICollection<ThanhToan>? ThanhToans { get; set; }
    }
}
