using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using WeatherApp.model;

namespace WeatherApp.view
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadSources();
        }

        private void LoadSources()
        {
            DbConnection db = new DbConnection();
            try
            {
                using (NpgsqlConnection conn = db.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT id, name, api_url, id_unit FROM sources;";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewSources.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

            private void dataGridViewSources_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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
    }
}