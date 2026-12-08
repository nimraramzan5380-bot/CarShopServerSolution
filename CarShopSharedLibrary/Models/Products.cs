
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace CarShopSharedLibrary.Models
{
    public class Products
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required , Range(0, 100000)]

        public decimal Price { get; set; }
        [Required,DisplayName(" Product Image ")]

        public string Base64Img { get; set; } = string.Empty;
        [Required, Range (1,99999)]
        public int Quantity { get; set; }

        public bool featured { get; set; } = false;

        public DateTime DateUploaded { get; set; } = DateTime.Now;
    }
}
