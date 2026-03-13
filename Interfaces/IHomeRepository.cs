using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public interface IHomeRepository
    {
        Task<IEnumerable<Product>> GetFeaturedProducts(int count = 8);
        Task<IEnumerable<Product>> GetDealsAndOffers(int count = 5);
        Task<IEnumerable<Product>> GetRecommendedItems(int count = 8);
        Task<IEnumerable<Product>> GetRecommendedItemsAsync(int count = 4); // Add this
        Task<IEnumerable<Category>> GetCategories();
        Task<IEnumerable<Supplier>> GetSuppliers();
        Task<IEnumerable<Service>> GetServices();
        Task<int> GetNewsletterSubscriberCount();
        Task<bool> SubscribeNewsletter(string email);
       
    }
}