using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task<IEnumerable<Product>> GetFeaturedProducts();
        Task<IEnumerable<Product>> GetRecommendedItems(int count = 8);
        Task<IEnumerable<Product>> GetFeaturedProducts(int count = 8);
        Task<IEnumerable<Product>> GetDealsAndOffers(int count = 5);
        Task<Product> GetProductById(int id);
        Task<IEnumerable<Product>> GetProductsByCategory(string category, int count = 4);
        Task<IEnumerable<Product>> SearchProducts(string searchTerm, string category = null, decimal? minPrice = null, decimal? maxPrice = null);
        Task<Product> CreateProduct(Product product);
        Task<bool> UpdateProduct(Product product);
        Task<bool> DeleteProduct(int id);
        Task<IEnumerable<string>> GetAllCategories();
       
        Task<IEnumerable<Product>> GetProductsPaginated(int page, int pageSize, string category = null, string search = null);
        Task<int> GetTotalProductsCount(string category = null, string search = null);
    }
}