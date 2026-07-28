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
    public partial class SetProductPrice : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public int ProductId { get; set; }
        public SetProductPrice()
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
        private int GetComboId(ComboBox cmb)
        {
            if (cmb.SelectedValue is int i)
                return i;
            if (cmb.SelectedValue is DataRowView drv)
                return Convert.ToInt32(drv["ProductID"]);
            return -1;
        }
        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1) return;
            if (cmbProduct.SelectedIndex == -1) return;

            int id = GetComboId(cmbProduct);
            if (id == -1) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT UnitCost, UnitPrice FROM dbo.Products WHERE ProductID = @id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        numUnitCost.Value = Convert.ToDecimal(reader["UnitCost"]);
                        numUnitPrice.Value = Convert.ToDecimal(reader["UnitPrice"]);
                    }
                }
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Pick a product first.");
                return;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_SetProductPrices", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = Convert.ToInt32(cmbProduct.SelectedValue);
                cmd.Parameters.Add("@UnitCost", SqlDbType.Decimal).Value = numUnitCost.Value;
                cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = numUnitPrice.Value;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = CurrentUser.UserId;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Prices updated.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not update prices: " + ex.Message);
                }
            }

        }
        private void SetProductPrice_Load(object sender, EventArgs e)
        {

        }

        private void productCodeTxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
