using Dapper;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(DapperContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Order>> GetUserOrders(int userId)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    // Get orders
                    var orders = await connection.QueryAsync<Order>(
                        "SELECT * FROM Orders WHERE UserId = @UserId ORDER BY OrderDate DESC",
                        new { UserId = userId });

                    // Get items for each order
                    foreach (var order in orders)
                    {
                        var items = await connection.QueryAsync<OrderItem>(
                            "SELECT * FROM OrderItems WHERE OrderId = @OrderId",
                            new { OrderId = order.Id });
                        order.Items = items.ToList();
                    }

                    return orders;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders for user {UserId}", userId);
                return new List<Order>();
            }
        }

        public async Task<Order> GetOrderById(int id)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var order = await connection.QueryFirstOrDefaultAsync<Order>(
                        "SELECT * FROM Orders WHERE Id = @Id",
                        new { Id = id });

                    if (order != null)
                    {
                        var items = await connection.QueryAsync<OrderItem>(
                            "SELECT * FROM OrderItems WHERE OrderId = @OrderId",
                            new { OrderId = id });
                        order.Items = items.ToList();
                    }

                    return order;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order {OrderId}", id);
                return null;
            }
        }

        public async Task<int> CreateOrder(Order order)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        // Insert order
                        var orderQuery = @"
                            INSERT INTO Orders (UserId, OrderDate, TotalAmount, Status, PaymentMethod, ShippingAddress)
                            VALUES (@UserId, @OrderDate, @TotalAmount, @Status, @PaymentMethod, @ShippingAddress);
                            SELECT CAST(SCOPE_IDENTITY() as int);";

                        var orderId = await connection.ExecuteScalarAsync<int>(orderQuery, new
                        {
                            UserId = order.UserId,
                            OrderDate = DateTime.Now,
                            TotalAmount = order.TotalAmount,
                            Status = "Pending",
                            PaymentMethod = order.PaymentMethod,
                            ShippingAddress = order.ShippingAddress
                        }, transaction);

                        // Insert order items
                        foreach (var item in order.Items)
                        {
                            var itemQuery = @"
                                INSERT INTO OrderItems (OrderId, ProductId, ProductName, Price, Quantity, ImageUrl)
                                VALUES (@OrderId, @ProductId, @ProductName, @Price, @Quantity, @ImageUrl);";

                            await connection.ExecuteAsync(itemQuery, new
                            {
                                OrderId = orderId,
                                ProductId = item.ProductId,
                                ProductName = item.ProductName,
                                Price = item.Price,
                                Quantity = item.Quantity,
                                ImageUrl = item.ImageUrl
                            }, transaction);
                        }

                        transaction.Commit();
                        return orderId;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for user {UserId}", order.UserId);
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatus(int id, string status)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var query = "UPDATE Orders SET Status = @Status WHERE Id = @Id";
                    var result = await connection.ExecuteAsync(query, new { Id = id, Status = status });
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} status", id);
                return false;
            }
        }

        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    return await connection.QueryAsync<Order>("SELECT * FROM Orders ORDER BY OrderDate DESC");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all orders");
                return new List<Order>();
            }
        }
    }
}