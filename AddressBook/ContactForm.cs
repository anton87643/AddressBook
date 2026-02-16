using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace AddressBook
{
    public partial class ContactForm : Form
    {
        private int? employeeId = null;

        public ContactForm(int? id = null)
        {
            InitializeComponent();
            employeeId = id;

            if (id.HasValue)
                LoadContact(id.Value);
        }

        private void LoadContact(int id)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand("SELECT * FROM employees WHERE EmployeeId=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtOrganization.Text = r["Organization"].ToString();
                    txtLastName.Text = r["LastName"].ToString();
                    txtFirstName.Text = r["FirstName"].ToString();
                    txtMiddleName.Text = r["MiddleName"].ToString();
                    txtPosition.Text = r["Position"].ToString();
                    txtEmail.Text = r["Email"].ToString();
                    txtMobilePhone.Text = r["MobilePhone"].ToString();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query;

                if (employeeId == null)
                {
                    query = @"INSERT INTO employees
                    (Organization, LastName, FirstName, MiddleName, Position, Email, MobilePhone, CreatedBy)
                    VALUES (@org,@ln,@fn,@mn,@pos,@em,@mob,@cb)";
                }
                else
                {
                    query = @"UPDATE employees SET
                    Organization=@org, LastName=@ln, FirstName=@fn,
                    MiddleName=@mn, Position=@pos,
                    Email=@em, MobilePhone=@mob
                    WHERE EmployeeId=@id";
                }

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@org", txtOrganization.Text);
                cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
                cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@mn", txtMiddleName.Text);
                cmd.Parameters.AddWithValue("@pos", txtPosition.Text);
                cmd.Parameters.AddWithValue("@em", txtEmail.Text);
                cmd.Parameters.AddWithValue("@mob", txtMobilePhone.Text);

                // Используем статическое поле CurrentUserId из Program
                cmd.Parameters.AddWithValue("@cb", Program.CurrentUserId);

                if (employeeId != null)
                    cmd.Parameters.AddWithValue("@id", employeeId);

                cmd.ExecuteNonQuery();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
