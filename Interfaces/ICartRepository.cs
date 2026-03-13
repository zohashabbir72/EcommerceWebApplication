using EcommerceMVC.Models;
using EcommerceMVC.ViewModel;

namespace EcommerceMVC.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartItemViewModel>> GetCartItemsAsync(int userId);  // Return type fixed
        Task AddToCartAsync(int userId, int productId, int quantity);
        Task RemoveItemAsync(int cartItemId);
        Task ClearCartAsync(int userId);
        Task UpdateQuantityAsync(int cartItemId, int quantity);
        Task<CartSummaryViewModel> GetCartSummaryAsync(int userId);
        Task<int> CreateOrderAsync(int userId);
    }
}