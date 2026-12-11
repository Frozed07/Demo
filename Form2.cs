using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Rudolf_guitarist
{
    public partial class Form2 : Form
    {
        private string connStr = "Server=localhost;Database=demo;Uid=root;Pwd=root;SslMode=Disabled;AllowPublicKeyRetrieval=True;";

        private DataTable dt = new DataTable();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Загружаем данные в таблицу
        private void LoadData()
        {
            int selectedId = GetSelectedId();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    // Берем все данные
                    string sql = "SELECT user_id, login, passwodl, is_blocked, is_admin FROM `user` ORDER BY user_id";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

                    dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    if (selectedId > 0)
                        SelectRowById(selectedId);
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
        }

        // id пользователя из выделенной строки (0 — ничего не выбрано)
        private int GetSelectedId()
        {
            DataRow? row = GetSelectedRow();
            if (row == null) return 0;
            return Convert.ToInt32(row["user_id"]);
        }

        private DataRow? GetSelectedRow()
        {
            if (dataGridView1.CurrentRow == null) return null;
            if (!(dataGridView1.CurrentRow.DataBoundItem is DataRowView view)) return null;
            return view.Row;
        }

        private void SelectRowById(int userId)
        {
            foreach (DataGridViewRow gridRow in dataGridView1.Rows)
            {
                if (gridRow.DataBoundItem is DataRowView view && Convert.ToInt32(view.Row["user_id"]) == userId)
                {
                    gridRow.Selected = true;
                    dataGridView1.CurrentCell = gridRow.Cells[0];
                    return;
                }
            }
        }

        // Клик по строке переносит данные в поля редактирования
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            FillInputsFromGrid();
        }

        private void FillInputsFromGrid()
        {
            DataRow? row = GetSelectedRow();
            if (row == null) return;

            txtLogin.Text = row["login"].ToString();
            txtPassword.Text = row["passwodl"].ToString();
            chkAdmin.Checked = ToFlag(row["is_admin"]);
            chkBlocked.Checked = ToFlag(row["is_blocked"]);
        }

        private static bool ToFlag(object value)
        {
            if (value == null || value == DBNull.Value) return false;
            return Convert.ToInt32(value) != 0;
        }

        private void ClearInputs()
        {
            txtLogin.Text = "";
            txtPassword.Text = "";
            chkAdmin.Checked = false;
            chkBlocked.Checked = false;
            dataGridView1.ClearSelection();
        }

        // Проверка: занят ли логин другим пользователем
        private bool LoginExists(MySqlConnection conn, string login, int excludeUserId)
        {
            string sql = "SELECT COUNT(*) FROM `user` WHERE login = @login AND user_id <> @id";
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@id", excludeUserId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool ValidateInputs()
        {
            if (txtLogin.Text.Trim().Length == 0)
            {
                MessageBox.Show("Введите логин.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return false;
            }
            if (txtPassword.Text.Trim().Length == 0)
            {
                MessageBox.Show("Введите пароль.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }
            return true;
        }

        // Кнопка "Добавить"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string login = txtLogin.Text.Trim();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    if (LoginExists(conn, login, 0))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует.", "Добавление",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = "INSERT INTO `user` (login, passwodl, is_blocked, is_admin) VALUES (@login, @pass, @blocked, @admin)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@blocked", chkBlocked.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@admin", chkAdmin.Checked ? 1 : 0);

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadData();
                ClearInputs();
                MessageBox.Show("Пользователь добавлен.", "Добавление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
        }

        // Кнопка "Изменить"
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DataRow? row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Выберите пользователя в таблице.", "Изменение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            int userId = Convert.ToInt32(row["user_id"]);
            string login = txtLogin.Text.Trim();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    if (LoginExists(conn, login, userId))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует.", "Изменение",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = "UPDATE `user` SET login = @login, passwodl = @pass, is_blocked = @blocked, is_admin = @admin WHERE user_id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@blocked", chkBlocked.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@admin", chkAdmin.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@id", userId);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Пользователь не найден. Обновите таблицу.", "Изменение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            LoadData();
                            return;
                        }
                    }
                }

                LoadData();
                MessageBox.Show("Данные сохранены!", "Изменение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
        }

        // Кнопка "Удалить"
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataRow? row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Выберите пользователя в таблице.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(row["user_id"]);
            string login = row["login"].ToString() ?? "";

            if (MessageBox.Show($"Удалить пользователя «{login}»?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM `user` WHERE user_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadData();
                ClearInputs();
                MessageBox.Show("Пользователь удалён.", "Удаление",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }

        // Кнопка "Обновить" — перечитывает данные из базы
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
