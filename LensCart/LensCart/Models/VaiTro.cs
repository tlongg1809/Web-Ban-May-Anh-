using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace LensCart.Models
{
    public class VaiTro
    {
        [Key]
        public int maVaiTro { get; set; }
        [Required(ErrorMessage = "Tên vai trò không được để trống")]
        public string tenVaiTro { get; set; }
        [ValidateNever]
        public ICollection<NguoiDung>? NguoiDungs { get; set; }
    }
}
