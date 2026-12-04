using System;
using System.Collections.Generic;
using System.Linq;  
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Data;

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

        public int Quantity { get; set; }

        public DateTime DateUploaded { get; set; } = DateTime.Now;
    }
}
