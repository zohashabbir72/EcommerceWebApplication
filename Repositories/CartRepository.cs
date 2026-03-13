
using Dapper;
using EcommerceMVC.Data;
using EcommerceMVC.Interfaces;
using EcommerceMVC.ViewModel;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;

namespace EcommerceMVC.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<CartRepository> _logger;
        private readonly DapperContext _context;

        public CartRepository(IConfiguration configuration, ILogger<CartRepository> logger, DapperContext context)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");
            _logger = logger;
            _context = context;
        }

        public async Task<List<CartItemViewModel>> GetCartItemsAsync(int userId)
        {
            var items = new List<CartItemViewModel>();

            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                string query = @"
                    SELECT 
                        c.Id as CartItemId, 
                        c.ProductId, 
                        p.Name, 
                        ISNULL(p.Description, '') as Description,
                        ISNULL(p.ImageUrl, '/images/default.png') as ImageUrl, 
                        p.Price, 
                        c.Quantity
                    FROM CartItems c
                    INNER JOIN Products p ON c.ProductId = p.Id
                    WHERE c.UserId = @UserId
                    ORDER BY c.AddedAt DESC";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    items.Add(new CartItemViewModel
                    {
                        CartItemId = reader.GetInt32(0),
                        ProductId = reader.GetInt32(1),
                        Name = reader.GetString(2),
                        Description = reader.GetString(3),
                        ImageUrl = reader.GetString(4),
                        Price = reader.GetDecimal(5),
                        Quantity = reader.GetInt32(6)
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart items for user {UserId}", userId);
            }

            return items;
        }

        public async Task<CartSummaryViewModel> GetCartSummaryAsync(int userId)
        {
            var items = await GetCartItemsAsync(userId);

            decimal subtotal = items.Sum(x => x.Price * x.Quantity);
            decimal discount = 0; // You can add discount logic here
            decimal tax = subtotal * 0.18m; // 18% GST

            return new CartSummaryViewModel
            {
                Items = items,
                Subtotal = subtotal,  
                Discount = discount,    
                Tax = tax                 
                                          
            };
        }

        public async Task AddToCartAsync(int userId, int productId, int quantity)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                // Check if product already in cart
                string checkQuery = @"
                    SELECT Id, Quantity FROM CartItems
                    WHERE UserId = @UserId AND ProductId = @ProductId";

                using SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@ProductId", productId);

                using SqlDataReader reader = await checkCmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    int cartId = reader.GetInt32(0);
                    int existingQty = reader.GetInt32(1);
                    reader.Close();

                    // Update existing cart item
                    string updateQuery = @"
                        UPDATE CartItems 
                        SET Quantity = @Quantity, AddedAt = @AddedAt 
                        WHERE Id = @Id";

                    using SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                    updateCmd.Parameters.AddWithValue("@Quantity", existingQty + quantity);
                    updateCmd.Parameters.AddWithValue("@AddedAt", DateTime.Now);
                    updateCmd.Parameters.AddWithValue("@Id", cartId);

                    await updateCmd.ExecuteNonQueryAsync();
                    _logger.LogInformation($"Updated cart item {cartId} with quantity {existingQty + quantity}");
                }
                else
                {
                    reader.Close();

                    // Insert new cart item
                    string insertQuery = @"
                        INSERT INTO CartItems (UserId, ProductId, Quantity, AddedAt)
                        VALUES (@UserId, @ProductId, @Quantity, @AddedAt)";

                    using SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@UserId", userId);
                    insertCmd.Parameters.AddWithValue("@ProductId", productId);
                    insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                    insertCmd.Parameters.AddWithValue("@AddedAt", DateTime.Now);

                    await insertCmd.ExecuteNonQueryAsync();
                    _logger.LogInformation($"Added product {productId} to cart for user {userId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding to cart for user {UserId}, product {ProductId}", userId, productId);
                throw;
            }
        }

        public async Task RemoveItemAsync(int cartItemId)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                string query = "DELETE FROM CartItems WHERE Id = @Id";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", cartItemId);

                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                _logger.LogInformation($"Removed cart item {cartItemId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cart item {CartItemId}", cartItemId);
                throw;
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                string query = "DELETE FROM CartItems WHERE UserId = @UserId";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                _logger.LogInformation($"Cleared cart for user {userId}, removed {rowsAffected} items");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cart for user {UserId}", userId);
                throw;
            }
        }

        public async Task UpdateQuantityAsync(int cartItemId, int quantity)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                string query = @"
                    UPDATE CartItems 
                    SET Quantity = @Quantity, AddedAt = @AddedAt 
                    WHERE Id = @Id";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@AddedAt", DateTime.Now);
                cmd.Parameters.AddWithValue("@Id", cartItemId);

                await cmd.ExecuteNonQueryAsync();
                _logger.LogInformation($"Updated cart item {cartItemId} quantity to {quantity}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart item {CartItemId} quantity", cartItemId);
                throw;
            }
        }

        public async Task<int> CreateOrderAsync(int userId)
        {
            try
            {
                // Get cart items
                var items = await GetCartItemsAsync(userId);

                if (!items.Any())
                {
                    throw new InvalidOperationException("Cart is empty");
                }

                using SqlConnection conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                // Start transaction
                using var transaction = conn.BeginTransaction();

                try
                {
                    // Calculate total
                    decimal totalAmount = items.Sum(x => x.Price * x.Quantity);

                    // Insert order
                    string orderQuery = @"
                        INSERT INTO Orders (UserId, OrderDate, TotalAmount, Status)
                        OUTPUT INSERTED.Id
                        VALUES (@UserId, @OrderDate, @TotalAmount, @Status)";

                    using SqlCommand orderCmd = new SqlCommand(orderQuery, conn, transaction);
                    orderCmd.Parameters.AddWithValue("@UserId", userId);
                    orderCmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                    orderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    orderCmd.Parameters.AddWithValue("@Status", "Pending");

                    int orderId = (int)await orderCmd.ExecuteScalarAsync();

                    // Insert order items
                    foreach (var item in items)
                    {
                        string itemQuery = @"
                            INSERT INTO OrderItems (OrderId, ProductId, ProductName, Price, Quantity, ImageUrl)
                            VALUES (@OrderId, @ProductId, @ProductName, @Price, @Quantity, @ImageUrl)";

                        using SqlCommand itemCmd = new SqlCommand(itemQuery, conn, transaction);
                        itemCmd.Parameters.AddWithValue("@OrderId", orderId);
                        itemCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                        itemCmd.Parameters.AddWithValue("@ProductName", item.Name);
                        itemCmd.Parameters.AddWithValue("@Price", item.Price);
                        itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        itemCmd.Parameters.AddWithValue("@ImageUrl", item.ImageUrl);

                        await itemCmd.ExecuteNonQueryAsync();
                    }

                    // Clear cart
                    await ClearCartAsync(userId);

                    transaction.Commit();
                    _logger.LogInformation($"Order {orderId} created for user {userId}");

                    return orderId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for user {UserId}", userId);
                throw;
            }
        }

    }


}