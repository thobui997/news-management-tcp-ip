using NewsManagement.Server.Database;
using NewsManagement.Server.Protocol;
using System.Net.Sockets;
using System.Text.Json;

namespace NewsManagement.Server.Handlers
{
    public class ClientHandler
    {
        private readonly TcpClient _client;
        private readonly CategoryRepository _categoryRepo;
        private readonly NewsRepository _newsRepo;

        public ClientHandler(TcpClient client, DbContext db)
        {
            _client = client;
            _categoryRepo = new CategoryRepository(db);
            _newsRepo = new NewsRepository(db);
        }

        public async Task HandleAsync()
        {
            using var stream = _client.GetStream();

            try
            {
                while (_client.Connected)
                {
                    var message = await Message.ReceiveAsync(stream);
                    if (message is null) break;

                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Action: {message.Action}");

                    var response = message.Action switch
                    {
                        "GET_CATEGORIES" => HandleGetCategories(),
                        "DELETE_CATEGORY" => HandleDeleteCategory(message.Payload),
                        "GET_NEWS" => HandleGetNews(),
                        "DELETE_NEWS" => HandleDeleteNews(message.Payload),
                        "GET_ARCHIVED_CATEGORIES" => HandleGetArchivedCategories(),
                        "GET_ARCHIVED_NEWS" => HandleGetArchivedNews(),
                        _ => new Message { Action = "ERROR", Payload = "Unknown action" }
                    };

                    await Message.SendAsync(stream, response);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client disconnected: {ex.Message}");
            }
        }

        private Message HandleGetCategories()
        {
            var data = _categoryRepo.GetAll();
            return new Message { Action = "CATEGORIES_RESULT", Payload = JsonSerializer.Serialize(data) };
        }

        private Message HandleDeleteCategory(string? payload)
        {
            if (int.TryParse(payload, out int id))
            {
                _categoryRepo.Delete(id);
                return new Message { Action = "DELETE_OK" };
            }
            return new Message { Action = "ERROR", Payload = "Invalid id" };
        }

        private Message HandleGetNews()
        {
            var data = _newsRepo.GetAll();
            return new Message { Action = "NEWS_RESULT", Payload = JsonSerializer.Serialize(data) };
        }

        private Message HandleDeleteNews(string? payload)
        {
            if (int.TryParse(payload, out int id))
            {
                _newsRepo.Delete(id);
                return new Message { Action = "DELETE_OK" };
            }
            return new Message { Action = "ERROR", Payload = "Invalid id" };
        }

        private Message HandleGetArchivedCategories()
        {
            var data = _categoryRepo.GetDeletedAll();
            return new Message { Action = "ARCHIVED_CATEGORIES_RESULT", Payload = JsonSerializer.Serialize(data) };
        }

        private Message HandleGetArchivedNews()
        {
            var data = _newsRepo.GetDeletedAll();
            return new Message { Action = "ARCHIVED_NEWS_RESULT", Payload = JsonSerializer.Serialize(data) };
        }
    }
}