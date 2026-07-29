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
    public partial class AdjustStock : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public AdjustStock()
        {
            InitializeComponent();
            Load += (s, e) => LoadProducts();
        }
        private void LoadProducts()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ProductID, ProductCode FROM dbo.Products " +
                "WHERE IsActive = 1 ORDER BY ProductCode", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                cmbProduct.DataSource = t;
                cmbProduct.DisplayMember = "ProductCode";
                cmbProduct.ValueMember = "ProductID";
                cmbProduct.SelectedIndex = -1;
            }
        }
        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1) { lblCurrentStock.Text = ""; return; }
            if (!(cmbProduct.SelectedValue is int id)) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("SELECT Stocks FROM dbo.Products WHERE ProductID = @id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                conn.Open();
                var stock = cmd.ExecuteScalar();
                lblCurrentStock.Text = stock?.ToString() ?? "";
            }
        }

        private void AdjustStock_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1) { MessageBox.Show("Pick a product"); return; }
            if (numChange.Value == 0) { MessageBox.Show("Enter a non-zero change"); return; }
            if (string.IsNullOrWhiteSpace(txtNote.Text))
            {
                MessageBox.Show("Please enter a reason for the adjustment");
                return;
            }
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_AdjustStock", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = Convert.ToInt32(cmbProduct.SelectedValue);
                cmd.Parameters.Add("@ChangeQty", SqlDbType.Int).Value = (int)numChange.Value;
                cmd.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = txtNote.Text.Trim();
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUser.UserId;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Stock adjusted");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not adjust stock: " + ex.Message);
                }
            }
        }
    }
}
