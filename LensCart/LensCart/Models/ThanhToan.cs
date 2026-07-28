using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class ThanhToan
    {
        [Key]
        public int maThanhToan {  get; set; }
        public int maDonHang { get; set; }
        public string phuongThuc {  get; set; }
        public DateTime ngayThanhToan { get; set; }
        public decimal soTien { get; set; }
        public int trangThai { get; set; }
        [ValidateNever]
        public DonHang? DonHang { get; set; }
    }
}
