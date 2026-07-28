using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class Login : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public Login()
        {
            InitializeComponent();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                 string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Enter both username and password.");
                return;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_VerifyLogin", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = txtPassword.Text;

                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CurrentUser.UserId = (int)reader["UserID"];
                            CurrentUser.Username = reader["Username"].ToString();
                            CurrentUser.Role = reader["RoleName"].ToString();
                            MessageBox.Show("Welcome, " + CurrentUser.Username + "!  Role: " + CurrentUser.Role);
                            var menu = new Form1();
                            menu.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }

        private void usernameTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
