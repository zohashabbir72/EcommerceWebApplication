using EcommerceMVC.Models;


namespace EcommerceMVC.ViewModel
{
    public class CartPageViewModel
    {
        public CartSummaryViewModel? CartSummary { get; set; }
        public List<Product>? RecommendedProducts { get; set; }

    }
}
