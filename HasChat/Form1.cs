using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System;

namespace HasChat
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _httpClient;

        public Form1()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            // Render.com URL'sini kullan:
            _httpClient.BaseAddress = new Uri("https://haschat.onrender.com/");
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var user = new { Username = txtUsername.Text, Password = txtPassword.Text };
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("auth/login", content);
                if (response.IsSuccessStatusCode)
                {
                    // Başarılı giriş – ChatForm aç
                    var chatForm = new ChatForm(txtUsername.Text);
                    chatForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Giriş başarısız");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Giriş sırasında bir hata oluştu: {ex.Message}");
            }
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            var user = new { Username = txtUsername.Text, Password = txtPassword.Text };
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("auth/register", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Kayıt başarılı!");
                }
                else
                {
                    MessageBox.Show("Kayıt başarısız");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt sırasında bir hata oluştu: {ex.Message}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
