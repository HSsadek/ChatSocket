using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener listener;
        private readonly List<ClientHandler> clients = new List<ClientHandler>();
        private bool isRunning;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtStatus.AppendText("Server başlatılıyor...\n");
            Thread serverThread = new Thread(StartServer);
            serverThread.IsBackground = true;
            serverThread.Start();
        }

        private void StartServer()
        {
            try
            {
                listener = new TcpListener(IPAddress.Any, 5000);
                listener.Start();
                isRunning = true;
                SafeUpdateStatus("Server dinleniyor...\n");

                while (isRunning)
                {
                    try
                    {
                        TcpClient newClient = listener.AcceptTcpClient();
                        ClientHandler clientHandler = new ClientHandler(newClient, this);

                        int clientCount;
                        lock (clients)
                        {
                            clients.Add(clientHandler);
                            clientCount = clients.Count;
                        }

                        SafeUpdateStatus($"Yeni client bağlandı: {clientHandler.Id}. Toplam client sayısı: {clientCount}\n");

                        Thread clientThread = new Thread(clientHandler.HandleClient);
                        clientThread.IsBackground = true;
                        clientThread.Start();
                    }
                    catch (SocketException)
                    {
                        if (isRunning)
                        {
                            SafeUpdateStatus("Client bağlantısında hata oluştu.\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SafeUpdateStatus($"Server hatası: {ex.Message}\n");
                MessageBox.Show(ex.Message, "Server Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SafeUpdateStatus(string message)
        {
            if (txtStatus.InvokeRequired)
            {
                Invoke((MethodInvoker)(() => txtStatus.AppendText(message)));
            }
            else
            {
                txtStatus.AppendText(message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMessage.Text))
                return;

            string message = txtMessage.Text;
            BroadcastMessage($"[Server] {message}");
            SafeUpdateStatus($"Server: {message}\n");
            txtMessage.Clear();
        }

        // BroadcastMessage now accepts an optional 'exclude' client so the sender doesn't receive their own message back.
        public void BroadcastMessage(string message, ClientHandler exclude = null)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            var disconnectedClients = new List<ClientHandler>();

            lock (clients)
            {
                foreach (var client in clients)
                {
                    if (ReferenceEquals(client, exclude))
                        continue;

                    try
                    {
                        if (client.IsConnected)
                        {
                            client.SendMessage(data);
                        }
                        else
                        {
                            disconnectedClients.Add(client);
                        }
                    }
                    catch
                    {
                        disconnectedClients.Add(client);
                    }
                }
            }

            // Remove disconnected clients outside the lock to avoid deadlocks.
            foreach (var client in disconnectedClients)
            {
                RemoveClient(client);
            }
        }

        public void RemoveClient(ClientHandler client)
        {
            lock (clients)
            {
                clients.Remove(client);
                client.Dispose();
                SafeUpdateStatus($"Client {client.Id} ({client.Name ?? "unknown"}) ayrıldı. Kalan client sayısı: {clients.Count}\n");
            }

            // Broadcast leave notification
            try
            {
                BroadcastMessage($"[Server] {client.Name ?? client.Id} ayrıldı.");
            }
            catch { }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isRunning = false;
            if (listener != null)
            {
                listener.Stop();
            }

            lock (clients)
            {
                foreach (var client in clients)
                {
                    client.Dispose();
                }
                clients.Clear();
            }

            base.OnFormClosing(e);
        }
    }

    public class ClientHandler : IDisposable
    {
        private readonly TcpClient client;
        private readonly NetworkStream stream;
        private readonly Form1 server;
        public string Id { get; }
        public string Name { get; private set; }
        public bool IsConnected => client?.Connected ?? false;

        public ClientHandler(TcpClient client, Form1 server)
        {
            this.client = client;
            this.stream = client.GetStream();
            this.server = server;

            try
            {
                Id = client.Client.RemoteEndPoint?.ToString() ?? Guid.NewGuid().ToString();
            }
            catch
            {
                Id = Guid.NewGuid().ToString();
            }
        }

        public void HandleClient()
        {
            byte[] buffer = new byte[1024];
            bool nameSet = false;

            while (IsConnected)
            {
                try
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                    if (!nameSet)
                    {
                        // First message from client is considered the nickname
                        Name = string.IsNullOrWhiteSpace(message) ? Id : message;
                        nameSet = true;
                        server.SafeUpdateStatus($"[{Id}] nickname: {Name}\n");
                        server.BroadcastMessage($"[Server] {Name} katıldı.");
                        continue;
                    }

                    // Normal message
                    server.SafeUpdateStatus($"[{Name}] {message}\n");
                    server.BroadcastMessage($"[{Name}] {message}", this);
                }
                catch
                {
                    break;
                }
            }

            server.RemoveClient(this);
        }

        public void SendMessage(byte[] data)
        {
            if (IsConnected && stream.CanWrite)
            {
                try
                {
                    stream.Write(data, 0, data.Length);
                }
                catch
                {
                    // On send error, remove the client from server list
                    server.RemoveClient(this);
                }
            }
        }

        public void Dispose()
        {
            try
            {
                stream?.Dispose();
                client?.Close();
                client?.Dispose();
            }
            catch
            {
                // Dispose sırasındaki hataları yoksay
            }
        }
    }
}
