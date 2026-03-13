using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public interface IMessageRepository
    {
        Task<IEnumerable<Message>> GetAllMessages();
        Task<Message> GetMessageById(int id);
        Task<bool> SendMessage(Message message);
        Task<bool> MarkAsRead(int id);
        Task<bool> DeleteMessage(int id);
        Task<int> GetUnreadCount();
    }
}