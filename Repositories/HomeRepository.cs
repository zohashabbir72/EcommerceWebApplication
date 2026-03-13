using Dapper;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using EcommerceMVC.ViewModel;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly DapperContext _context;

        public HomeRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetFeaturedProducts(int count = 8)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                         WHERE IsFeatured = 1 
                         ORDER BY CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new { Count = count });
                return products.ToList();
            }
        }

        public async Task<IEnumerable<Product>> GetDealsAndOffers(int count = 5)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                         WHERE OldPrice IS NOT NULL AND OldPrice > Price
                         ORDER BY (OldPrice - Price) DESC";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new { Count = count });
                return products.ToList();
            }
        }

        //public async Task<IEnumerable<Product>> GetRecommendedItems(int count = 8)
        //{
        //    var query = @"SELECT TOP (@Count) * FROM Products 
        //                 WHERE Rating >= 4.0 
        //                 ORDER BY Orders DESC, Rating DESC";

        //    using (var connection = _context.CreateConnection())
        //    {
        //        var products = await connection.QueryAsync<Product>(query, new { Count = count });
        //        return products.ToList();
        //    }
        //}
        public async Task<IEnumerable<Product>> GetRecommendedItems(int count = 10)  // Default 10 karo
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                  WHERE Rating >= 4.5 
                  ORDER BY Rating DESC, Orders DESC";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new { Count = count });
                return products.ToList();
            }
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            var query = @"SELECT Id, Name, ImageUrl, Icon, ProductCount FROM Categories 
                         ORDER BY ProductCount DESC";

            using (var connection = _context.CreateConnection())
            {
                var categories = await connection.QueryAsync<Category>(query);
                return categories.ToList();
            }
        }

        public async Task<IEnumerable<Supplier>> GetSuppliers()
        {
            var query = @"SELECT Id, Name, Country, FlagIcon, Website FROM Suppliers 
                         WHERE IsActive = 1 
                         ORDER BY Name";

            using (var connection = _context.CreateConnection())
            {
                var suppliers = await connection.QueryAsync<Supplier>(query);
                return suppliers.ToList();
            }
        }

        public async Task<IEnumerable<Service>> GetServices()
        {
            var query = @"SELECT Id, Title, Description, Icon, ImageUrl, DisplayOrder 
                         FROM Services 
                         ORDER BY DisplayOrder";

            using (var connection = _context.CreateConnection())
            {
                var services = await connection.QueryAsync<Service>(query);
                return services.ToList();
            }
        }

        public async Task<int> GetNewsletterSubscriberCount()
        {
            var query = "SELECT COUNT(*) FROM NewsletterSubscribers WHERE IsActive = 1";
            using (var connection = _context.CreateConnection())
            {
                var count = await connection.ExecuteScalarAsync<int>(query);
                return count;
            }
        }

        public async Task<bool> SubscribeNewsletter(string email)
        {
            var query = @"IF NOT EXISTS (SELECT 1 FROM NewsletterSubscribers WHERE Email = @Email)
                         INSERT INTO NewsletterSubscribers (Email, SubscribedAt, IsActive) 
                         VALUES (@Email, GETDATE(), 1)";

            using (var connection = _context.CreateConnection())
            {
                var result = await connection.ExecuteAsync(query, new { Email = email });
                return result > 0;
            }
        }
        
        public async Task<IEnumerable<Product>> GetRecommendedItemsAsync(int count = 4)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                  WHERE Rating >= 4.5 
                  ORDER BY Rating DESC, Orders DESC";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new { Count = count });
                return products.ToList();
            }
        }
    }
}