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
    public partial class EditSupplier : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public int ContactId { get; set; }
        public EditSupplier()
        {
            InitializeComponent();
            Load += (s, e) => LoadSupplier();
        }
        private void LoadSupplier()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT CompanyName, ContactPerson, ContactNumber, Email " +
                "FROM dbo.Contacts WHERE ContactID = @id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = ContactId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["CompanyName"].ToString();
                        txtContactPerson.Text = reader["ContactPerson"].ToString();
                        txtPhoneNumber.Text = reader["ContactNumber"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Supplier not found.");
                        this.Close();
                    }
                }
            }
        }
        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ContactID", SqlDbType.Int).Value = ContactId;
                cmd.Parameters.Add("@ContacType", SqlDbType.Int).Value = 2;  // 2 = supplier
                cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
                cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar, 50).Value = ValueOrNull(txtContactPerson.Text);
                cmd.Parameters.Add("@ContactNumber", SqlDbType.NVarChar, 11).Value = ValueOrNull(txtPhoneNumber.Text);
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 50).Value = ValueOrNull(txtEmail.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier updated.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not update supplier: " + ex.Message);
                }
            }
        }
        private object ValueOrNull(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? (object)DBNull.Value : text.Trim();
        }

        private void EditSupplier_Load(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
