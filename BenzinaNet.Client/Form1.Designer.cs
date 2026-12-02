namespace BenzinaNet.Client
{
    partial class LoginForm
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
        private void InitializeComponent() {
            lblPassword = new Label();
            txtLogin = new TextBox();
            btnLogin = new Button();
            lblLogin = new Label();
            txtPassword = new TextBox();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(244, 134);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(49, 15);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Пароль";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(244, 99);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(100, 23);
            txtLogin.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(250, 198);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(84, 30);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(244, 81);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(41, 15);
            lblLogin.TabIndex = 3;
            lblLogin.Text = "Логин";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(244, 152);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(250, 53);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(73, 15);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Бензина нет";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 411);
            Controls.Add(lblTitle);
            Controls.Add(txtPassword);
            Controls.Add(lblLogin);
            Controls.Add(btnLogin);
            Controls.Add(txtLogin);
            Controls.Add(lblPassword);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximumSize = new Size(600, 450);
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Бензина нет — вход в систему";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPassword;
        private TextBox txtLogin;
        private Button btnLogin;
        private Label lblLogin;
        private TextBox txtPassword;
        private Label lblTitle;
    }
}
