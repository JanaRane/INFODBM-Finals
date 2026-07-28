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
    public partial class EditProduct : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public int ProductId { get; set; }
        public EditProduct()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                LoadCategories();
                LoadProduct();
            };
        }
        private void LoadCategories()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT CategoryID, CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                cmbCategory.DataSource = t;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = -1;
            }
        }
        private void LoadProduct()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ProductCode, Description, Unit, Stocks, CategoryID, ReorderLevel " +
                "FROM dbo.Products WHERE ProductID = @id", conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = ProductId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtProductCode.Text = reader["ProductCode"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        txtUnit.Text = reader["Unit"].ToString().Trim();
                        numStocks.Value = Convert.ToDecimal(reader["Stocks"]);
                        numReorderLevel.Value = Convert.ToDecimal(reader["ReorderLevel"]);
                        if (reader["CategoryID"] != DBNull.Value)
                            cmbCategory.SelectedValue = Convert.ToInt32(reader["CategoryID"]);
                        else
                            cmbCategory.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("Product not found.");
                        this.Close();
                    }
                }
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Product Code is required.");
                return;
            }
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateProduct", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductId;
                cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 50).Value = txtProductCode.Text.Trim();
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 150).Value = txtDescription.Text.Trim();
                cmd.Parameters.Add("@Unit", SqlDbType.NChar, 10).Value = txtUnit.Text.Trim();
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = cmbCategory.SelectedValue ?? (object)DBNull.Value;
                cmd.Parameters.Add("@ReorderLevel", SqlDbType.Int).Value = (int)numReorderLevel.Value;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not update product: " + ex.Message);
                }
            }
        }
        private void EditProduct_Load(object sender, EventArgs e)
        {

        }

        private void productCodeTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
