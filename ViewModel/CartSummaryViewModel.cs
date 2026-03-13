namespace EcommerceMVC.ViewModel
{
    public class CartSummaryViewModel
    {
        public List<CartItemViewModel> Items { get; set; }

        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Total => Subtotal - Discount + Tax;
        public int ItemCount => Items?.Sum(x => x.Quantity) ?? 0;

    }
}
