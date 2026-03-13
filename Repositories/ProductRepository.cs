
using Dapper;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly DapperContext _context;

        public ProductRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            var query = "SELECT * FROM Products ORDER BY CreatedAt DESC";
            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query);
                return products.ToList();
            }
        }

        public async Task<IEnumerable<Product>> GetFeaturedProducts()
        {
            var query = "SELECT TOP 8 * FROM Products WHERE IsFeatured = 1 ORDER BY CreatedAt DESC";
            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query);
                return products.ToList();
            }
        }

        public async Task<Product> GetProductById(int id)
        {
            var query = "SELECT * FROM Products WHERE Id = @Id";
            using (var connection = _context.CreateConnection())
            {
                var product = await connection.QuerySingleOrDefaultAsync<Product>(query, new { Id = id });
                return product;
            }
        }

        public async Task<IEnumerable<Product>> GetProductsByCategory(string category)
        {
            var query = "SELECT * FROM Products WHERE Category = @Category OR SubCategory = @Category ORDER BY CreatedAt DESC";
            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new { Category = category });
                return products.ToList();
            }
        }

        public async Task<IEnumerable<Product>> SearchProducts(string searchTerm, string category = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var query = "SELECT * FROM Products WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query += " AND (Name LIKE @SearchTerm OR Description LIKE @SearchTerm OR Brand LIKE @SearchTerm)";
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query += " AND (Category = @Category OR SubCategory = @Category)";
            }

            if (minPrice.HasValue)
            {
                query += " AND Price >= @MinPrice";
            }

            if (maxPrice.HasValue)
            {
                query += " AND Price <= @MaxPrice";
            }

            query += " ORDER BY CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new
                {
                    SearchTerm = $"%{searchTerm}%",
                    Category = category,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice
                });
                return products.ToList();
            }
        }

        public async Task<Product> CreateProduct(Product product)
        {
            var query = @"INSERT INTO Products (Name, Description, Price, OldPrice, ImageUrl, Category, SubCategory, 
                          Stock, Rating, Orders, FreeShipping, Brand, Color, Size, Material, IsFeatured, CreatedAt)
                          VALUES (@Name, @Description, @Price, @OldPrice, @ImageUrl, @Category, @SubCategory, 
                          @Stock, @Rating, @Orders, @FreeShipping, @Brand, @Color, @Size, @Material, @IsFeatured, @CreatedAt);
                          SELECT CAST(SCOPE_IDENTITY() as int)";

            var parameters = new DynamicParameters(product);
            parameters.Add("CreatedAt", DateTime.Now);

            using (var connection = _context.CreateConnection())
            {
                var id = await connection.QuerySingleAsync<int>(query, parameters);
                product.Id = id;
                return product;
            }
        }

        public async Task<bool> UpdateProduct(Product product)
        {
            var query = @"UPDATE Products SET 
                         Name = @Name, Description = @Description, Price = @Price, 
                         OldPrice = @OldPrice, ImageUrl = @ImageUrl, Category = @Category, 
                         SubCategory = @SubCategory, Stock = @Stock, Rating = @Rating, 
                         Orders = @Orders, FreeShipping = @FreeShipping, Brand = @Brand, 
                         Color = @Color, Size = @Size, Material = @Material, IsFeatured = @IsFeatured
                         WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                var rowsAffected = await connection.ExecuteAsync(query, product);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var query = "DELETE FROM Products WHERE Id = @Id";
            using (var connection = _context.CreateConnection())
            {
                var rowsAffected = await connection.ExecuteAsync(query, new { Id = id });
                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<string>> GetAllCategories()
        {
            var query = "SELECT DISTINCT Category FROM Products WHERE Category IS NOT NULL UNION SELECT DISTINCT SubCategory FROM Products WHERE SubCategory IS NOT NULL";
            using (var connection = _context.CreateConnection())
            {
                var categories = await connection.QueryAsync<string>(query);
                return categories.ToList();
            }
        }
        public async Task<IEnumerable<Product>> GetProductsPaginated(int page, int pageSize, string category = null, string search = null)
        {
            var query = @"SELECT * FROM Products 
                  WHERE (@Category IS NULL OR Category = @Category OR SubCategory = @Category)
                  AND (@Search IS NULL OR Name LIKE '%' + @Search + '%' OR Description LIKE '%' + @Search + '%')
                  ORDER BY Id 
                  OFFSET @Offset ROWS 
                  FETCH NEXT @PageSize ROWS ONLY";

            var offset = (page - 1) * pageSize;

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new
                {
                    Category = category,
                    Search = search,
                    Offset = offset,
                    PageSize = pageSize
                });
                return products.ToList();
            }
        }

        public async Task<int> GetTotalProductsCount(string category = null, string search = null)
        {
            var query = @"SELECT COUNT(*) FROM Products 
                  WHERE (@Category IS NULL OR Category = @Category OR SubCategory = @Category)
                  AND (@Search IS NULL OR Name LIKE '%' + @Search + '%' OR Description LIKE '%' + @Search + '%')";

            using (var connection = _context.CreateConnection())
            {
                var count = await connection.ExecuteScalarAsync<int>(query, new { Category = category, Search = search });
                return count;
            }
        }

        //public async Task<IEnumerable<Product>> GetProductsByCategory(string category, int count = 4)
        //{
        //    var query = @"SELECT TOP (@Count) * FROM Products 
        //          WHERE Category = @Category OR SubCategory = @Category
        //          ORDER BY CreatedAt DESC";

        //    using (var connection = _context.CreateConnection())
        //    {
        //        var products = await connection.QueryAsync<Product>(query, new { Category = category, Count = count });
        //        return products.ToList();
        //    }
        //}
        public async Task<IEnumerable<Product>> GetFeaturedProducts(int count = 8)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                  WHERE IsFeatured = 1 
                  ORDER BY CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Product>(query, new { Count = count });
            }
        }

        public async Task<IEnumerable<Product>> GetDealsAndOffers(int count = 5)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                  WHERE OldPrice IS NOT NULL AND OldPrice > Price
                  ORDER BY (OldPrice - Price) DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Product>(query, new { Count = count });
            }
        }

        public async Task<IEnumerable<Product>> GetRecommendedItems(int count = 8)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                  WHERE Rating >= 4.5 
                  ORDER BY Rating DESC, Orders DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Product>(query, new { Count = count });
            }
        }

        public async Task<IEnumerable<Product>> GetProductsByCategory(string category, int count = 4)
        {
            var query = @"SELECT TOP (@Count) * FROM Products 
                  WHERE Category = @Category
                  ORDER BY CreatedAt DESC";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Product>(query, new { Category = category, Count = count });
            }
        }

        public async Task<int> GetTotalProductsCount()
        {
            var query = "SELECT COUNT(*) FROM Products";
            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(query);
            }
        }
        public async Task<IEnumerable<Product>> SearchProducts(string searchTerm)
        {
            var query = @"SELECT * FROM Products 
                  WHERE Name LIKE @SearchTerm 
                     OR Description LIKE @SearchTerm 
                     OR Brand LIKE @SearchTerm
                  ORDER BY 
                      CASE WHEN Name LIKE @SearchTerm THEN 1 ELSE 2 END,
                      Rating DESC, 
                      Orders DESC";

            using (var connection = _context.CreateConnection())
            {
                var products = await connection.QueryAsync<Product>(query, new
                {
                    SearchTerm = $"%{searchTerm}%"
                });
                return products.ToList();
            }
        }
    }
}