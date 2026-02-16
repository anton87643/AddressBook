using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AddressBook
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadContacts(); // Загрузка сотрудников при старте
        }

        // ==========================================
        // Меню Файл/Выход
        // ==========================================
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ==========================================
        // Меню Помощь/О программе
        // ==========================================
        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Адресная книга\nВерсия 1.0", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==========================================
        // Кнопки панели инструментов
        // ==========================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new ContactForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadContacts();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["EmployeeId"].Value);
                using (var form = new ContactForm(id))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadContacts();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["EmployeeId"].Value);
                var confirm = MessageBox.Show("Удалить выбранного сотрудника?", "Подтверждение", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (var conn = Database.GetConnection())
                    {
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM employees WHERE EmployeeId=@id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadContacts();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadContacts();
        }

        // ==========================================
        // Поиск
        // ==========================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadContacts(txtSearch.Text.Trim());
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LoadContacts(txtSearch.Text.Trim());
            }
        }

        // ==========================================
        // Загрузка сотрудников в dgvContacts
        // ==========================================
        private void LoadContacts(string filter = "")
        {
            dgvContacts.DataSource = null;

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT EmployeeId, Organization, LastName, FirstName, MiddleName, Position, Email, MobilePhone FROM employees";

                if (!string.IsNullOrEmpty(filter))
                {
                    query += " WHERE LastName LIKE @f OR FirstName LIKE @f OR MiddleName LIKE @f OR Organization LIKE @f";
                }

                var cmd = new MySqlCommand(query, conn);
                if (!string.IsNullOrEmpty(filter))
                    cmd.Parameters.AddWithValue("@f", "%" + filter + "%");

                var adapter = new MySqlDataAdapter(cmd);
                var table = new System.Data.DataTable();
                adapter.Fill(table);

                dgvContacts.DataSource = table;
            }
        }
    }
}
