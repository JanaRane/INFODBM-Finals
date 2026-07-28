using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace INFODBM_Finals
{
    public partial class AddSupplier : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public AddSupplier()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_AddContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ContacType", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
                cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar, 50).Value = ValueOrNull(txtContactPerson.Text);
                cmd.Parameters.Add("@ContactNumber", SqlDbType.NVarChar, 11).Value = ValueOrNull(txtPhoneNumber.Text);
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value = ValueOrNull(txtEmail.Text);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier saved.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not save supplier: " + ex.Message);
                }
            }
        }
        private object ValueOrNull(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? (object)DBNull.Value : text.Trim();
        }
        private void AddSupplier_Load(object sender, EventArgs e)
        {

        }
    }
}
