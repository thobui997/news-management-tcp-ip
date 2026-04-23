using System.Text;
using System.Text.Json;

namespace NewsManagement.Server.Protocol
{
    public class Message
    {
        public string Action { get; set; } = string.Empty;
        public string? Payload { get; set; }

        public static async Task SendAsync(Stream stream, Message message)
        {
            byte[] json = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            byte[] length = BitConverter.GetBytes(json.Length);
            await stream.WriteAsync(length);
            await stream.WriteAsync(json);
        }

        public static async Task<Message?> ReceiveAsync(Stream stream)
        {
            byte[] lengthBuffer = new byte[4];
            await stream.ReadExactlyAsync(lengthBuffer);

            int bodyLength = BitConverter.ToInt32(lengthBuffer);
            byte[] bodyBuffer = new byte[bodyLength];
            await stream.ReadExactlyAsync(bodyBuffer);

            return JsonSerializer.Deserialize<Message>(Encoding.UTF8.GetString(bodyBuffer));
        }
    }
}