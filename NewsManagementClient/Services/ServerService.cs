using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using NewsManagement.Client.Models;

namespace NewsManagement.Client.Services
{
    public class ServerService : IDisposable
    {
        private const string Host = "localhost";
        private const int Port = 9000;

        private TcpClient? _client;
        private NetworkStream? _stream;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public async Task ConnectAsync()
        {
            _client?.Dispose();
            _client = new TcpClient();
            await _client.ConnectAsync(Host, Port);
            _stream = _client.GetStream();
        }

        private bool IsConnected => _client?.Connected == true;

        private async Task EnsureConnectedAsync()
        {
            if (!IsConnected)
                await ConnectAsync();
        }

        private async Task SendMessageAsync(string action, string? payload = null)
        {
            var msg = new { Action = action, Payload = payload };
            byte[] json = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(msg));
            byte[] length = BitConverter.GetBytes(json.Length);
            await _stream!.WriteAsync(length);
            await _stream!.WriteAsync(json);
        }

        private async Task<(string Action, string? Payload)> ReceiveMessageAsync()
        {
            byte[] lengthBuf = new byte[4];
            await _stream!.ReadExactlyAsync(lengthBuf);

            int bodyLen = BitConverter.ToInt32(lengthBuf);
            byte[] bodyBuf = new byte[bodyLen];
            await _stream!.ReadExactlyAsync(bodyBuf);

            using var doc = JsonDocument.Parse(Encoding.UTF8.GetString(bodyBuf));
            string action = doc.RootElement.GetProperty("Action").GetString() ?? "";
            string? payload = doc.RootElement.TryGetProperty("Payload", out var p) ? p.GetString() : null;
            return (action, payload);
        }

        private async Task<(string Action, string? Payload)> RequestAsync(string action, string? payload = null)
        {
            await _lock.WaitAsync();
            try
            {
                await EnsureConnectedAsync();
                await SendMessageAsync(action, payload);
                return await ReceiveMessageAsync();
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            var (_, payload) = await RequestAsync("GET_CATEGORIES");
            return Deserialize<List<Category>>(payload) ?? [];
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await RequestAsync("DELETE_CATEGORY", id.ToString());
        }

        public async Task<List<News>> GetNewsAsync()
        {
            var (_, payload) = await RequestAsync("GET_NEWS");
            return Deserialize<List<News>>(payload) ?? [];
        }

        public async Task DeleteNewsAsync(int id)
        {
            await RequestAsync("DELETE_NEWS", id.ToString());
        }

        public async Task<List<Category>> GetArchivedCategoriesAsync()
        {
            var (_, payload) = await RequestAsync("GET_ARCHIVED_CATEGORIES");
            return Deserialize<List<Category>>(payload) ?? [];
        }

        public async Task<List<News>> GetArchivedNewsAsync()
        {
            var (_, payload) = await RequestAsync("GET_ARCHIVED_NEWS");
            return Deserialize<List<News>>(payload) ?? [];
        }

        private static T? Deserialize<T>(string? json)
        {
            if (json is null) return default;
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        public void Dispose()
        {
            _stream?.Dispose();
            _client?.Dispose();
            _lock.Dispose();
        }
    }
}
