using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Rudolf_guitarist
{
    public partial class Form1 : Form
    {

        private string connStr = "Server=localhost;Database=demo;Uid=root;Pwd=root;SslMode=Disabled;AllowPublicKeyRetrieval=True;";
        private int[] correctOrder = { 1, 2, 3, 4 };
        private bool isLocked = false;
        private int selectedIndex = -1;
        private PictureBox[] pictures;
        private int[] currentOrder = { 1, 2, 3, 4 };
        private int failedAttempts = 0;
        public Form1()
        {
            InitializeComponent();
            pictures = new PictureBox[] { pic1, pic2, pic3, pic4 };
            for (int i = 0; i < pictures.Length; i++)
            {
                int index = i;
                pictures[i].Click += (s, e) => Picture_Click(index);
            }
            LoadCaptchaImages();
        }
        private void LoadCaptchaImages()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            Random rnd = new Random();
            int[] order = { 1, 2, 3, 4 };
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                int temp = order[i];
                order[i] = order[j];
                order[j] = temp;
            }
            currentOrder = order;
            for (int i = 0; i < 4; i++)
            {
                pictures[i].Image = Image.FromFile(Path.Combine(basePath, $"img{currentOrder[i]}.png"));
                pictures[i].SizeMode = PictureBoxSizeMode.Zoom;
                pictures[i].BorderStyle = BorderStyle.FixedSingle;
            }
            selectedIndex = -1;
            ResetHighlights();
        }
        private void Picture_Click(int index)
        {
            if (isLocked) return;
            if (selectedIndex == -1)
            {
                selectedIndex = index;
                pictures[index].BorderStyle = BorderStyle.Fixed3D;
                pictures[index].BackColor = Color.LightBlue;
            }
            else if (selectedIndex == index)
            {
                selectedIndex = -1;
                ResetHighlights();
            }
            else
            {
                Image tempImg = pictures[selectedIndex].Image;
                pictures[selectedIndex].Image = pictures[index].Image;
                pictures[index].Image = tempImg;

                int tempNum = currentOrder[selectedIndex];
                currentOrder[selectedIndex] = currentOrder[index];
                currentOrder[index] = tempNum;
                selectedIndex = -1;
                ResetHighlights();
            }
        }
        private void ResetHighlights()
        {
            foreach (var pic in pictures)
            {
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.BackColor = Color.Transparent;
            }
        }
        private void btnShuffle_Click(object sender, EventArgs e)
        {
            if (isLocked) return;
            LoadCaptchaImages();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (isLocked)
            {
                lblMessage.Text = "Аккаунт заблокирован.";
                lblMessage.ForeColor = Color.Red;
                return;
            }
            bool captchaOk = true;
            for (int i = 0; i < 4; i++)
            {
                if (currentOrder[i] != correctOrder[i]) { captchaOk = false; break; }
            }
            if (!captchaOk)
            {
                lblMessage.Text = "Неверный порядок картинок!";
                lblMessage.ForeColor = Color.Red;
                LoadCaptchaImages();
                return;
            }
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Введите логин и пароль.";
                lblMessage.ForeColor = Color.Red;
                return;
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string selectSql = "SELECT user_id, passwodl, is_blocked FROM `user` WHERE login = @login";
                    using (MySqlCommand cmd = new MySqlCommand(selectSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                lblMessage.Text = "Неверный логин или пароль.";
                                lblMessage.ForeColor = Color.Red;
                                LoadCaptchaImages();
                                return;
                            }

                            int userId = reader.GetInt32("user_id");
                            string dbPassword = reader.GetString("passwodl");


                            bool dbLocked = reader.GetInt32("is_blocked") == 1;
                            if (dbLocked)
                            {
                                isLocked = true;
                                lblMessage.Text = "Аккаунт заблокирован.";
                                lblMessage.ForeColor = Color.Red;
                                btnLogin.Enabled = false;
                                txtLogin.Enabled = false;
                                txtPassword.Enabled = false;
                                return;
                            }

                            if (dbPassword == password)
                            {

                                reader.Close();
                                failedAttempts = 0;
                                lblMessage.Text = "Успешный вход!";
                                lblMessage.ForeColor = Color.White;
                                Form2 adminForm = new Form2();
                                adminForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                failedAttempts++;
                                reader.Close();

                                if (failedAttempts >= 3)
                                {

                                    using (MySqlCommand lockCmd = new MySqlCommand("UPDATE `user` SET is_blocked = 1 WHERE user_id = @id", conn))
                                    {
                                        lockCmd.Parameters.AddWithValue("@id", userId);
                                        lockCmd.ExecuteNonQuery();
                                    }

                                    isLocked = true;
                                    lblMessage.Text = "Аккаунт заблокирован после 3 неудачных попыток!";
                                    lblMessage.ForeColor = Color.Red;
                                    btnLogin.Enabled = false;
                                    txtLogin.Enabled = false;
                                    txtPassword.Enabled = false;
                                }
                                else
                                {
                                    lblMessage.Text = $"Неверный логин или пароль. Осталось попыток: {3 - failedAttempts}";
                                    lblMessage.ForeColor = Color.Red;
                                }
                                LoadCaptchaImages();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Ошибка БД: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
            }
        }
    }
}