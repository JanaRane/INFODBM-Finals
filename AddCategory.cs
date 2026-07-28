using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class AddCategory : Form
    {
        private static readonly string ConnString =
            ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public AddCategory()
        {
            InitializeComponent();
        }

        private void textCategoryAdd_TextChanged(object sender, EventArgs e)
        {

        }

        private void BUTNSAVE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textCategoryAdd.Text))
            {
                MessageBox.Show("Category name is required.");
                return;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_AddCategory", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 50).Value = textCategoryAdd.Text.Trim();

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Category added.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not add category: " + ex.Message);
                }
            }
        }

        private void object_997cc333_4107_41bf_a460_3a93248f4189_Load(object sender, EventArgs e)
        {

        }
    }
}
