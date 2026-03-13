using Dapper;
using EcommerceMVC.Data;
using EcommerceMVC.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace EcommerceMVC.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly DapperContext _context;
        private readonly ILogger<MessageRepository> _logger;

        public MessageRepository(DapperContext context, ILogger<MessageRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Message>> GetAllMessages()
        {
            try
            {
                var query = "SELECT * FROM Messages ORDER BY SentAt DESC";
                using (var connection = _context.CreateConnection())
                {
                    return await connection.QueryAsync<Message>(query);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all messages");
                return new List<Message>();
            }
        }

        public async Task<Message> GetMessageById(int id)
        {
            try
            {
                var query = "SELECT * FROM Messages WHERE Id = @Id";
                using (var connection = _context.CreateConnection())
                {
                    return await connection.QueryFirstOrDefaultAsync<Message>(query, new { Id = id });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting message {MessageId}", id);
                return null;
            }
        }

        public async Task<bool> SendMessage(Message message)
        {
            try
            {
                var query = @"
                    INSERT INTO Messages (Name, Email, PhoneNumber, Subject, Message, SentAt, IsRead, IpAddress)
                    VALUES (@Name, @Email, @PhoneNumber, @Subject, @Content, @SentAt, @IsRead, @IpAddress)";

                using (var connection = _context.CreateConnection())
                {
                    var result = await connection.ExecuteAsync(query, message);
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message from {Email}", message.Email);
                return false;
            }
        }

        public async Task<bool> MarkAsRead(int id)
        {
            try
            {
                var query = "UPDATE Messages SET IsRead = 1 WHERE Id = @Id";
                using (var connection = _context.CreateConnection())
                {
                    var result = await connection.ExecuteAsync(query, new { Id = id });
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message {MessageId} as read", id);
                return false;
            }
        }

        public async Task<bool> DeleteMessage(int id)
        {
            try
            {
                var query = "DELETE FROM Messages WHERE Id = @Id";
                using (var connection = _context.CreateConnection())
                {
                    var result = await connection.ExecuteAsync(query, new { Id = id });
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting message {MessageId}", id);
                return false;
            }
        }

        public async Task<int> GetUnreadCount()
        {
            try
            {
                var query = "SELECT COUNT(*) FROM Messages WHERE IsRead = 0";
                using (var connection = _context.CreateConnection())
                {
                    return await connection.ExecuteScalarAsync<int>(query);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread count");
                return 0;
            }
        }
    }
}