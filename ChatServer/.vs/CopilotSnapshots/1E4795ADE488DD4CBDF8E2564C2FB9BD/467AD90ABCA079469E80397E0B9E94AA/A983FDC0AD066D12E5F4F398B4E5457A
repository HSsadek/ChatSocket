using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream stream;
        Thread receiveThread;
        private string nickname;
        private volatile bool running;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            nickname = AskNickname();

            try
            {
                client = new TcpClient();
                client.Connect("127.0.0.1", 5000);
                stream = client.GetStream();
                txtStatus.AppendText("Server'a bağlandı.\n");

                // Send nickname as the first message
                if (!string.IsNullOrEmpty(nickname) && stream.CanWrite)
                {
                    byte[] nameData = Encoding.UTF8.GetBytes(nickname);
                    stream.Write(nameData, 0, nameData.Length);
                }

                running = true;
                receiveThread = new Thread(ReceiveMessages) { IsBackground = true };
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        private string AskNickname()
        {
            string result = null;

            using (Form prompt = new Form())
            {
                prompt.Width = 300;
                prompt.Height = 150;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = "Kullanıcı Adı";
                prompt.StartPosition = FormStartPosition.CenterParent;
                Label textLabel = new Label() { Left = 10, Top = 10, Text = "Lütfen kullanıcı adınızı girin:" };
                TextBox inputBox = new TextBox() { Left = 10, Top = 35, Width = 260 };
                Button confirmation = new Button() { Text = "Tamam", Left = 200, Width = 70, Top = 65, DialogResult = DialogResult.OK };
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    result = inputBox.Text.Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(result))
            {
                result = "User_" + Guid.NewGuid().ToString().Substring(0, 6);
            }

            return result;
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            int bytesRead;
            try
            {
                while (running)
                {
                    bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                        break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    // Display message as-is (server includes sender info)
                    Invoke((MethodInvoker)(() => txtStatus.AppendText(message + "\n")));
                }
            }
            catch
            {
                // read error or stream closed
            }

            running = false;
            Invoke((MethodInvoker)(() => txtStatus.AppendText("Bağlantı koptu.\n")));
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (stream != null && stream.CanWrite && !string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                string msg = txtMessage.Text.Trim();
                byte[] data = Encoding.UTF8.GetBytes(msg);
                try
                {
                    stream.Write(data, 0, data.Length);
                    txtStatus.AppendText($"You: {msg}\n");
                    txtMessage.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gönderme hatası: " + ex.Message);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            running = false;
            try
            {
                // Closing the stream will cause Read to throw and the receive thread to exit
                stream?.Close();
                client?.Close();
            }
            catch { }

            try
            {
                if (receiveThread != null && receiveThread.IsAlive)
                {
                    receiveThread.Join(500);
                }
            }
            catch { }

            base.OnFormClosing(e);
        }
    }
}
