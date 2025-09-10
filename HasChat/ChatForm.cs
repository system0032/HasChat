using System;
using System.Windows.Forms;
using Microsoft.AspNetCore.SignalR.Client;

namespace HasChat
{
    public partial class ChatForm : Form
    {
        private HubConnection? _hubConnection;
        private string _username;

        public ChatForm(string username)
        {
            InitializeComponent();
            _username = username;
        }

        private async void ChatForm_Load(object sender, EventArgs e)
        {
            // Render.com URL'sini kullan:
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("https://haschat.onrender.com/chatHub")
                .Build();

            // Sunucudan mesaj geldiğinde:
            _hubConnection.On<string, string>("ReceiveMessage", (user, message) =>
            {
                this.Invoke((Action)(() =>
                {
                    lstMessages.Items.Add($"{user}: {message}");
                }));
            });

            try
            {
                await _hubConnection.StartAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting connection: {ex.Message}");
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMessage.Text))
            {
                try
                {
                    if (_hubConnection != null)
                    {
                        await _hubConnection.InvokeAsync("SendMessage", _username, txtMessage.Text);
                    }
                    else
                    {
                        MessageBox.Show("Hub bağlantısı henüz kurulmadı.");
                    }
                    txtMessage.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error sending message: {ex.Message}");
                }
            }
        }
    }
}
