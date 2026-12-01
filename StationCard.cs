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
            this.Size = new Size(320, 120);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Margin = new Padding(10);

            lblName = new Label { Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10) };
            lblAddress = new Label { AutoSize = true, Location = new Point(10, 35) };
            lblFuel = new Label { AutoSize = true, Location = new Point(10, 60) };
            lblQueue = new Label { AutoSize = true, Location = new Point(10, 85), ForeColor = Color.DarkRed };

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
        }
    }
}