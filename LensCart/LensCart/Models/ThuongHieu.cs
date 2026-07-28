using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class ThuongHieu
    {
        [Key]
        public int maThuongHieu {  get; set; }
        [Required(ErrorMessage = "Tên thương hiệu không được để trống")]
        public string tenThuongHieu { get; set; }
        [Required(ErrorMessage = "Chọn quốc gia của thương hiệu")]
        public string quocGia { get; set; }
        [ValidateNever]
        public ICollection<SanPham>? SanPhams { get; set; }
    }
}
