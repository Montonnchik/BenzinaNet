namespace DriverApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            btnRefresh = new Button();
            flowStations = new FlowLayoutPanel();
            cmbFilter = new ComboBox();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.Location = new Point(256, 53);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(297, 27);
            txtSearch.TabIndex = 0;
            txtSearch.Text = "txtSearch";
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.ControlLightLight;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.Black;
            btnRefresh.Location = new Point(334, 86);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(184, 29);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // flowStations
            // 
            flowStations.AutoScroll = true;
            flowStations.BackColor = SystemColors.ButtonShadow;
            flowStations.Dock = DockStyle.Bottom;
            flowStations.Location = new Point(0, 125);
            flowStations.Name = "flowStations";
            flowStations.Size = new Size(834, 502);
            flowStations.TabIndex = 2;
            // 
            // cmbFilter
            // 
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Все", "АИ-92", "АИ-95", "АИ-100", "ДТ" });
            cmbFilter.Location = new Point(559, 53);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(89, 28);
            cmbFilter.TabIndex = 3;
            cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            ClientSize = new Size(834, 627);
            Controls.Add(cmbFilter);
            Controls.Add(flowStations);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearch);
            ForeColor = Color.ForestGreen;
            Name = "Form1";
            Text = "Benzina_Net";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Button btnRefresh;
        private FlowLayoutPanel flowStations;
        private ComboBox cmbFilter;
    }
}
