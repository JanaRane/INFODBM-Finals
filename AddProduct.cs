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
    public partial class AddProduct : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        public AddProduct()
        {
            InitializeComponent();
            Load += (s, e) => LoadCategories();
        }

        private void LoadCategories()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT CategoryID, CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);

                cmbCategory.DataSource = table;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
                cmbCategory.SelectedIndex = -1;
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
            using (var cmd = new SqlCommand("dbo.sp_AddProduct", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 50).Value = txtProductCode.Text.Trim();
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 150).Value = txtDescription.Text.Trim();
                cmd.Parameters.Add("@Unit", SqlDbType.NChar, 10).Value = txtUnit.Text.Trim();
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = cmbCategory.SelectedValue ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Stocks", SqlDbType.Int).Value = (int)numStocks.Value;
                cmd.Parameters.Add("@ReorderLevel", SqlDbType.Int).Value = (int)numReorderLevel.Value;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product saved.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not save product: " + ex.Message);
                }
            }
        }

        private void productCodeTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddProduct_Load(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
