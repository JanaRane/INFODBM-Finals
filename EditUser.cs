using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class EditUser : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        public int TargetUserId { get; set; }
        public EditUser()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                LoadRoles();
                LoadUser();
            };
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
            }
        }
        private void LoadUser()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT u.Username, r.RoleName " +
                "FROM dbo.Users u JOIN dbo.Roles r ON u.RoleID = r.RoleID " +
                "WHERE u.UserID = @id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = TargetUserId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtUsername.Text = reader["Username"].ToString();
                        txtUsername.Enabled = false;
                        cmbRole.Text = reader["RoleName"].ToString();
                    }
                }
            }
        }
        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedIndex == -1) { MessageBox.Show("Pick a role."); return; }
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TargetUserID", SqlDbType.Int).Value = TargetUserId;
                cmd.Parameters.Add("@RoleName", SqlDbType.NVarChar, 20).Value = cmbRole.Text;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUser.UserId;
                cmd.Parameters.Add("@NewPassword", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(txtPassword.Text) ? (object)DBNull.Value : txtPassword.Text;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User updated.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not update user: " + ex.Message);
                }
            }
        }
        private void cmbRole_Load(object sender, EventArgs e)
        {

        }
    }
}
