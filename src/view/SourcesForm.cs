using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using WeatherApp.model;

namespace WeatherApp.view
{
    public partial class SourcesForm : Form  //посмотреть что такое partial
    {
        public SourcesForm() //переименовать форму 2 в нормальное название
        {
            InitializeComponent();
            LoadSources();
        }

        private void LoadSources()
        {
            try
            {
                WeatherRepository repo = new WeatherRepository();
                dataGridViewSources.DataSource = repo.GetAllSources();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке источников: " + ex.Message);
            }
        }

        private void dataGridViewSources_CellDoubleClick(object sender, DataGridViewCellEventArgs e) //разобраться что значит метод ob
        {
            if (e.RowIndex >= 0)
            {
                // Берем данные из выбранной строки
                string name = dataGridViewSources.Rows[e.RowIndex].Cells["name"].Value.ToString();
                string url = dataGridViewSources.Rows[e.RowIndex].Cells["api_url"].Value.ToString();

                // Открываем карточку
                SourceDetailsForm detailsForm = new SourceDetailsForm(name, url);
                detailsForm.ShowDialog();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}