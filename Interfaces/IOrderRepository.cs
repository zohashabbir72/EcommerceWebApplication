using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetUserOrders(int userId);
        Task<Order> GetOrderById(int id);
        Task<int> CreateOrder(Order order);
        Task<bool> UpdateOrderStatus(int id, string status);
        Task<IEnumerable<Order>> GetAllOrders();
    }
}