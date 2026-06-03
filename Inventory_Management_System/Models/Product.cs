// Models/Product.cs

using System;
using System.ComponentModel.DataAnnotations;

namespace Inventory_Management_System.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}