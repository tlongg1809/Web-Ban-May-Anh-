using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace LensCart.Models
{
    public class DanhMuc
    {
        [Key]
        public int maDanhMuc { get ; set; }
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        public string tenDanhMuc { get; set; }
        public string? moTa {  get; set; }
        //Tập hợp nhiều sản phẩm
        [ValidateNever]
        public ICollection<SanPham>? SanPhams { get; set; }

    }
}
