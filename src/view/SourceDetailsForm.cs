using System;
using System.Windows.Forms;
using System.Net.Http;
using System.Threading.Tasks;

namespace WeatherApp.view
{
    public partial class SourceDetailsForm : Form
    {
        private string apiUrl;

        public SourceDetailsForm(string name, string url)
        {
            InitializeComponent();
            lblName.Text = "Источник: " + name;
            lblUrl.Text = "URL: " + url;
            apiUrl = url;
        }

        private async void btnCheckConnection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(apiUrl))
            {
                MessageBox.Show("URL не задан!");
                return;
            }

            btnCheckConnection.Enabled = false; // Блокируем кнопку на время проверки
            MessageBox.Show("Проверяем соединение...");

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5); // Ждем максимум 5 секунд
                    var response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                        MessageBox.Show($"Успех! Сервер ответил: {response.StatusCode}");
                    else
                        MessageBox.Show($"Сервер доступен, но вернул ошибку: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка соединения: " + ex.Message);
            }
            finally
            {
                btnCheckConnection.Enabled = true; // Включаем кнопку обратно
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}