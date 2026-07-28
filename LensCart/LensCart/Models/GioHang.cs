using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class GioHang
    {
        [Key]
        public int maGioHang { get; set; }
        public int maNguoiDung { get; set; }
        public DateTime ngayTao { get; set; }
        [ValidateNever]
        public NguoiDung? NguoiDung { get; set; }
        [ValidateNever]
        public ICollection<ChiTietGioHang>? ChiTietGioHangs { get; set; }
    }
}
