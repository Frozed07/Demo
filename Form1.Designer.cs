namespace Rudolf_guitarist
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
            label1 = new Label();
            label2 = new Label();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            pic1 = new PictureBox();
            btnRefresh = new Button();
            lblMessage = new Label();
            pic2 = new PictureBox();
            pic3 = new PictureBox();
            pic4 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic4).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(85, 137);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 0;
            label1.Text = "Пароль";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(85, 78);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Логин";
            // 
            // txtLogin
            // 
            txtLogin.BackColor = Color.LightGray;
            txtLogin.Location = new Point(175, 70);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(161, 23);
            txtLogin.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.LightGray;
            txtPassword.Location = new Point(175, 137);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(161, 23);
            txtPassword.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnLogin.Location = new Point(85, 209);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(251, 33);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // pic1
            // 
            pic1.BackColor = Color.Transparent;
            pic1.BackgroundImageLayout = ImageLayout.None;
            pic1.Location = new Point(140, 256);
            pic1.Margin = new Padding(0);
            pic1.Name = "pic1";
            pic1.Size = new Size(69, 63);
            pic1.SizeMode = PictureBoxSizeMode.Zoom;
            pic1.TabIndex = 5;
            pic1.TabStop = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRefresh.Location = new Point(195, 391);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(74, 34);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnShuffle_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(85, 428);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(10, 15);
            lblMessage.TabIndex = 8;
            lblMessage.Text = " ";
            // 
            // pic2
            // 
            pic2.BackColor = Color.Transparent;
            pic2.BackgroundImageLayout = ImageLayout.None;
            pic2.Location = new Point(209, 256);
            pic2.Margin = new Padding(0);
            pic2.Name = "pic2";
            pic2.Size = new Size(69, 63);
            pic2.SizeMode = PictureBoxSizeMode.Zoom;
            pic2.TabIndex = 9;
            pic2.TabStop = false;
            // 
            // pic3
            // 
            pic3.BackColor = Color.Transparent;
            pic3.BackgroundImageLayout = ImageLayout.None;
            pic3.Location = new Point(140, 319);
            pic3.Margin = new Padding(0);
            pic3.Name = "pic3";
            pic3.Size = new Size(69, 63);
            pic3.SizeMode = PictureBoxSizeMode.Zoom;
            pic3.TabIndex = 10;
            pic3.TabStop = false;
            // 
            // pic4
            // 
            pic4.BackColor = Color.Transparent;
            pic4.BackgroundImageLayout = ImageLayout.None;
            pic4.Location = new Point(209, 319);
            pic4.Margin = new Padding(0);
            pic4.Name = "pic4";
            pic4.Size = new Size(69, 63);
            pic4.SizeMode = PictureBoxSizeMode.Zoom;
            pic4.TabIndex = 11;
            pic4.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(429, 463);
            Controls.Add(pic4);
            Controls.Add(pic3);
            Controls.Add(pic2);
            Controls.Add(lblMessage);
            Controls.Add(btnRefresh);
            Controls.Add(pic1);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private PictureBox pic1;
        private Button btnRefresh;
        private Label lblMessage;
        private PictureBox pic2;
        private PictureBox pic3;
        private PictureBox pic4;
    }
}
