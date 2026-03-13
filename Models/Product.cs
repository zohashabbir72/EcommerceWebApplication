using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public int Stock { get; set; }
        public double Rating { get; set; }
        public int Orders { get; set; }
        public bool FreeShipping { get; set; }
        public string Brand { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public string Material { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}