using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoHuuToan_231230925_de02.Models
{
    public class DHTCatalog
    {
        [Key]
        public int hvtId { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        public string hvtCateName { get; set; }

        [Range(100, 5000, ErrorMessage = "Giá phải nằm trong khoảng 100 đến 5000")]
        public double hvtCatePrice { get; set; }

        public int hvtCateQty { get; set; }

        [RegularExpression(@".*\.(jpg|png|gif|tiff)$", ErrorMessage = "File ảnh phải có đuôi .jpg, .png, .gif hoặc .tiff")]
        public string hvtPicture { get; set; }

        public string hvtCateActive { get; set; } // “Active” / “Non-Active”

        [NotMapped]
        public double hvtTotal => hvtCatePrice * hvtCateQty;
    }
}
