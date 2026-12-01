using System;
using System.Drawing;
using System.Windows.Forms;

namespace DriverApp
{
    public class StationCard : UserControl
    {
        private Label lblName;
        private Label lblAddress;
        private Label lblFuel;
        private Label lblQueue;

        public StationCard()
        {
            // Размер карточки (сделаем чуть шире, чтобы текст влезал)
            this.Size = new Size(520, 220);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Margin = new Padding(10);
            this.Padding = new Padding(10); // Внутренние отступы

            // Название (жирный, крупный шрифт)
            lblName = new Label 
            { 
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                AutoSize = true, Location = new Point(10, 10),
            ForeColor = Color.FromArgb(33, 37, 41) // Темно-серый
            };

            // Адрес (чуть меньше, серый)
            lblAddress = new Label 
            { 
                Font = new Font("Segoe UI", 9, FontStyle.Regular), 
                AutoSize = true, 
                Location = new Point(10, 40), 
                ForeColor = Color.Gray 
            };

            // Топливо (средний шрифт)
            lblFuel = new Label
            {
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(10, 65),
                ForeColor = Color.FromArgb(33, 37, 41)
            };

            // Очередь (сделаем аккуратный синий или зеленый цвет)
            lblQueue = new Label 
            { 
                Font = new Font("Segoe UI", 9, FontStyle.Bold), 
                AutoSize = true, 
                Location = new Point(10, 170), 
                ForeColor = Color.SeaGreen 
            };

            this.Controls.Add(lblName);
            this.Controls.Add(lblAddress);
            this.Controls.Add(lblFuel);
            this.Controls.Add(lblQueue);
        }

        public void SetData(string name, string address, string fuel, string queue)
        {
            lblName.Text = name;
            lblAddress.Text = address;
            lblFuel.Text = fuel;
            lblQueue.Text = queue;

            // Скрываем пустые поля
            lblFuel.Visible = !string.IsNullOrEmpty(fuel);
            lblQueue.Visible = !string.IsNullOrEmpty(queue);
        }
    }
}