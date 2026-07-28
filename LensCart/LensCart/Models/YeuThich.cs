using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class YeuThich
    {
        [Key]
        public int maYeuThich {  get; set; }
        public int maSanPham { get; set; }
        public int maNguoiDung { get; set; }
        public DateTime ngayThem { get; set; }
        [ValidateNever]
        public SanPham? SanPham { get; set; }
        [ValidateNever]
        public NguoiDung? NguoiDung { get; set; }
    }
}
