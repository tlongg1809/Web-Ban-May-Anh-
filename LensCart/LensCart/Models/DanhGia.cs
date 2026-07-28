using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class DanhGia
    {
        [Key]
        public int maDanhGia { get; set; }
        public int maSanPham { get; set; }
        public int maNguoiDung { get; set; }
        public int soSao {  get; set; }
        public string noiDung { get; set; }
        public DateTime ngayDanhGia { get; set; }
        [ValidateNever]
        public SanPham? SanPham { get; set; }
        [ValidateNever]
        public NguoiDung? NguoiDung { get; set; }
        
    }
}
