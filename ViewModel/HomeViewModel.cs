using System.Collections.Generic;

namespace EcommerceMVC.Models
{
    public class HomeViewModel
    {
        public IEnumerable<Product> FeaturedProducts { get; set; }
        public IEnumerable<Product> DealsAndOffers { get; set; }
        public IEnumerable<Product> RecommendedItems { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Supplier> Suppliers { get; set; }
        public IEnumerable<Service> Services { get; set; }
        public Dictionary<string, IEnumerable<Product>> ProductsByCategory { get; set; }
    }

    //public class Category
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string ImageUrl { get; set; }
    //    public int ProductCount { get; set; }
    //    public string Icon { get; set; }
    //}

    //public class Supplier
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string Country { get; set; }
    //    public string FlagIcon { get; set; }
    //    public string Website { get; set; }
    //}

    //public class Service
    //{
    //    public int Id { get; set; }
    //    public string Title { get; set; }
    //    public string Description { get; set; }
    //    public string Icon { get; set; }
    //    public string ImageUrl { get; set; }
    //    public int DisplayOrder { get; set; }
    //}
}