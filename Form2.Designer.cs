namespace Rudolf_guitarist
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Login = new DataGridViewTextBoxColumn();
            Password = new DataGridViewTextBoxColumn();
            Admin = new DataGridViewCheckBoxColumn();
            blocked = new DataGridViewCheckBoxColumn();
            labelLogin = new Label();
            txtLogin = new TextBox();
            labelPassword = new Label();
            txtPassword = new TextBox();
            chkAdmin = new CheckBox();
            chkBlocked = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Login, Password, Admin, blocked });
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(591, 433);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // Login
            // 
            Login.DataPropertyName = "login";
            Login.HeaderText = "Логин";
            Login.Name = "Login";
            Login.ReadOnly = true;
            Login.Width = 150;
            // 
            // Password
            // 
            Password.DataPropertyName = "passwodl";
            Password.HeaderText = "Пароль";
            Password.Name = "Password";
            Password.ReadOnly = true;
            Password.Width = 150;
            // 
            // Admin
            // 
            Admin.DataPropertyName = "is_admin";
            Admin.HeaderText = "Администратор";
            Admin.Name = "Admin";
            Admin.ReadOnly = true;
            Admin.Width = 120;
            // 
            // blocked
            // 
            blocked.DataPropertyName = "is_blocked";
            blocked.HeaderText = "Заблокирован";
            blocked.Name = "blocked";
            blocked.ReadOnly = true;
            blocked.Width = 110;
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Location = new Point(646, 15);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(41, 15);
            labelLogin.TabIndex = 1;
            labelLogin.Text = "Логин";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(646, 35);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(146, 23);
            txtLogin.TabIndex = 2;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(646, 67);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(49, 15);
            labelPassword.TabIndex = 3;
            labelPassword.Text = "Пароль";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(646, 87);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(146, 23);
            txtPassword.TabIndex = 4;
            // 
            // chkAdmin
            // 
            chkAdmin.AutoSize = true;
            chkAdmin.Location = new Point(646, 119);
            chkAdmin.Name = "chkAdmin";
            chkAdmin.Size = new Size(113, 19);
            chkAdmin.TabIndex = 5;
            chkAdmin.Text = "Администратор";
            chkAdmin.UseVisualStyleBackColor = true;
            // 
            // chkBlocked
            // 
            chkBlocked.AutoSize = true;
            chkBlocked.Location = new Point(646, 144);
            chkBlocked.Name = "chkBlocked";
            chkBlocked.Size = new Size(106, 19);
            chkBlocked.TabIndex = 6;
            chkBlocked.Text = "Заблокирован";
            chkBlocked.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(646, 178);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(146, 30);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(646, 214);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(146, 30);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Изменить";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(646, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(146, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(646, 286);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(146, 30);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 457);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(chkBlocked);
            Controls.Add(chkAdmin);
            Controls.Add(txtPassword);
            Controls.Add(labelPassword);
            Controls.Add(txtLogin);
            Controls.Add(labelLogin);
            Controls.Add(dataGridView1);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Панель Администратора";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Label labelLogin;
        private Label labelPassword;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private CheckBox chkAdmin;
        private CheckBox chkBlocked;
        private DataGridViewTextBoxColumn Login;
        private DataGridViewTextBoxColumn Password;
        private DataGridViewCheckBoxColumn Admin;
        private DataGridViewCheckBoxColumn blocked;
    }
}
