using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManager.Models
{
    public class Product
    {
        [Key]
        public int IDPro { get; set; }

        [Required]
        [Display(Name = "Tên sản phẩm")]
        public string NamePro { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        public string DecriptionPro { get; set; } = string.Empty;

        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Display(Name = "Ảnh")]
        public string ImagePro { get; set; } = string.Empty;

        [NotMapped]
        [Display(Name = "Chọn ảnh")]
        public IFormFile ImagePath { get; set; }  = null!;
    }
}
