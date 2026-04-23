using NewsManagement.Server.Database;
using NewsManagement.Server.Handlers;
using System.Net;
using System.Net.Sockets;

var db = new DbContext();
var listener = new TcpListener(IPAddress.Any, 9000);
listener.Start();

Console.WriteLine("Server listening on port 9000...");

while (true)
{
    TcpClient tcpClient = await listener.AcceptTcpClientAsync();
    _ = Task.Run(() => new ClientHandler(tcpClient, db).HandleAsync());
}