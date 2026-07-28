using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class AddUser : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public AddUser()
        {
            InitializeComponent();
            Load += (s, e) => LoadRoles();
        }
        private void LoadRoles()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("SELECT RoleID, RoleName FROM dbo.Roles ORDER BY RoleName", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                cmbRole.DataSource = t;
                cmbRole.DisplayMember = "RoleName";
                cmbRole.ValueMember = "RoleID";
                cmbRole.SelectedIndex = -1;
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { MessageBox.Show("Username is required."); return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Password is required."); return; }
            if (cmbRole.SelectedIndex == -1) { MessageBox.Show("Pick a role."); return; }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_CreateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = txtPassword.Text;
                cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 20).Value = cmbRole.Text;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUser.UserId;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User created.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not create user: " + ex.Message);
                }
            }
        }
        

        private void AddUser_Load(object sender, EventArgs e)
        {

        }
    }
}
