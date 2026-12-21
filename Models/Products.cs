using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Product_Management_ADO.Models
{
    public class Products
    {
        public int ProductId { get; set; }
        [Required(ErrorMessage = "Please enter product name.")]
        [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Please select category.")]
        [StringLength(50)]
        public string Category { get; set; }

        [Required(ErrorMessage = "Please enter product price.")]
        [Range(typeof(decimal), "0", "9999999999.99",ErrorMessage = "Price must be zero or greater.")]
        public decimal? Price { get; set; }


        [Required(ErrorMessage = "Please enter product quantity.")]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be zero or greater.")]
        public int Quantity { get; set;  }


        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description {get; set;}
        public DateTime? CreatedDate {get; set;}
    }
}