using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using WeatherApp.model;
using WeatherApp.src.model;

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
                List<Source> sources = repo.GetAllSources();
                dataGridViewSources.DataSource = sources;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке источников: " + ex.Message);
            }
        }

        private void dataGridViewSources_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Берем данные из выбранной строки (теперь имена свойств из класса Source)
                string name = dataGridViewSources.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                string url = dataGridViewSources.Rows[e.RowIndex].Cells["ApiUrl"].Value.ToString(); // <-- Изменили на ApiUrl

                SourceDetailsForm detailsForm = new SourceDetailsForm(name, url);
                detailsForm.ShowDialog();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}