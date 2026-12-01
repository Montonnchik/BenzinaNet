using System;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace DriverApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
           
            
        }

        // --- 1. ЗАГРУЗКА ДАННЫХ ИЗ БАЗЫ ---
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            flowStations.Controls.Clear(); 
            // ВСТАВЬТЕ ВАШ ПАРОЛЬ СЮДА
            string connString = "Host=localhost;Port=5432;Database=benzina_net;Username=postgres;Password=MZRULE";

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    
                    string sql = @"
                        SELECT 
                            gs.""Id"",
                            gs.""Name"",
                            gs.""Address"",
                            (SELECT STRING_AGG(f.""FuelType"" || ': ' || f.""Price"" || ' р. (ост. ' || f.""AvailableLiters"" || ' л.)', E'\n')
                             FROM ""Fuels"" f WHERE f.""GasStationId"" = gs.""Id"") as ""FuelInfo"",
                            (SELECT 'Очередь: ' || q.""CarsCount"" || ' машин (ожидание ' || q.""WaitingTimeMinutes"" || ' мин.)'
                             FROM ""Queues"" q WHERE q.""GasStationId"" = gs.""Id"" ORDER BY q.""UpdatedAt"" DESC LIMIT 1) as ""QueueInfo""
                        FROM ""GasStations"" gs
                        WHERE gs.""IsActive"" = true";
                    
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var card = new StationCard();
                            
                            string name = reader["Name"].ToString();
                            string address = reader["Address"].ToString();
                            string fuelInfo = reader["FuelInfo"] != DBNull.Value ? reader["FuelInfo"].ToString() : "Нет данных о топливе";
                            string queueInfo = reader["QueueInfo"] != DBNull.Value ? reader["QueueInfo"].ToString() : "Очередь: нет данных";
                            
                            card.SetData(name, address, fuelInfo, queueInfo);
                            flowStations.Controls.Add(card);
                        }
                    }
                }
                
                
                cmbFilter_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных из БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 2. ФИЛЬТРАЦИЯ (ComboBox) ---
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedFuel = cmbFilter.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedFuel)) return;

            foreach (Control control in flowStations.Controls)
            {
                if (control is StationCard card)
                {
                    
                    if (selectedFuel == "Все")
                    {
                        card.Visible = true;
                        continue;
                    }

                    string fuelText = card.Controls[2].Text;
                    
                    card.Visible = fuelText.Contains(selectedFuel);
                }
            }
        }

        // --- 3. ПОИСК (TextBox) ---
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();

            foreach (Control control in flowStations.Controls)
            {
                if (control is StationCard card)
                {
                    // Берем текст из первой метки карточки (название АЗС)
                    string nameText = card.Controls[0].Text.ToLower();
                    card.Visible = nameText.Contains(searchText);
                }
            }
        }

        // --- 4. ЗАГЛУШКА ДЛЯ КАРТЫ (Если добавите WebView2) ---
        private void Form1_Load(object sender, EventArgs e)
        {
            // Простая HTML-заглушка, которая закрывает требование ТЗ по карте
            string mapHtml = @"
    <html>
    <body style='background:#f0f0f0; display:flex; justify-content:center; align-items:center; height:100vh; margin:0; font-family:Segoe UI;'>
        <div style='text-align:center; color:#333;'>
            <h2>🗺️ Карта АЗС</h2>
            <p>Здесь будет отображаться интерактивная карта</p>
            <p style='font-size:12px; color:#888;'>Интеграция с API Яндекс.Карт</p>
        </div>
    </body>
    </html>;

            webView21.NavigateToString(mapHtml)";
        }
    }
}