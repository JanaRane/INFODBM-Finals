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
    public partial class AddPurchaseOrder : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        private DataTable _lines;
        public AddPurchaseOrder()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                SetupLinesTable();
                LoadSuppliers();
                LoadProducts();
            };
        }
        private void SetupLinesTable()
        {
            _lines = new DataTable();
            _lines.Columns.Add("ProductID", typeof(int));
            _lines.Columns.Add("ProductName", typeof(string));
            _lines.Columns.Add("Qty", typeof(int));

            dgvLines.DataSource = _lines;
            dgvLines.AllowUserToAddRows = false;
            if (dgvLines.Columns["ProductID"] != null)
                dgvLines.Columns["ProductID"].Visible = false;
        }
        private void LoadSuppliers()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ContactID, CompanyName FROM dbo.Contacts " +
                "WHERE ContactType = 2 AND IsActive = 1 ORDER BY CompanyName", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                cmbSupplier.DataSource = t;
                cmbSupplier.DisplayMember = "CompanyName";
                cmbSupplier.ValueMember = "ContactID";
                cmbSupplier.SelectedIndex = -1;
            }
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
        private void saveBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddPurchaseOrder_Load(object sender, EventArgs e)
        {

        }

        private void btnAddLine_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1) { MessageBox.Show("Pick a product."); return; }
            if (numQty.Value <= 0) { MessageBox.Show("Quantity must be more than zero."); return; }

            int productId = Convert.ToInt32(cmbProduct.SelectedValue);
            foreach (DataRow r in _lines.Rows)
            {
                if ((int)r["ProductID"] == productId)
                {
                    MessageBox.Show("That product is already in the list.");
                    return;
                }
            }
            _lines.Rows.Add(productId, cmbProduct.Text, (int)numQty.Value);
        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dgvLines.CurrentRow?.DataBoundItem is DataRowView drv)
                drv.Row.Delete();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedIndex == -1) { MessageBox.Show("Select a supplier."); return; }
            if (_lines.Rows.Count == 0) { MessageBox.Show("Add at least one product line."); return; }

            var tvp = new DataTable();
            tvp.Columns.Add("ProductID", typeof(int));
            tvp.Columns.Add("Qty", typeof(int));
            foreach (DataRow r in _lines.Rows)
                tvp.Rows.Add(r["ProductID"], r["Qty"]);

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_CreateOrder", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderType", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@ContactID", SqlDbType.Int).Value = Convert.ToInt32(cmbSupplier.SelectedValue);
                cmd.Parameters.Add("@OrderDate", SqlDbType.Date).Value = dtpOrderDate.Value.Date;

                var linesParam = cmd.Parameters.AddWithValue("@Lines", tvp);
                linesParam.SqlDbType = SqlDbType.Structured;
                linesParam.TypeName = "dbo.OrderLineType";

                try
                {
                    conn.Open();
                    object newOid = cmd.ExecuteScalar();
                    MessageBox.Show("Purchase order created. OID: " + newOid);
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not create order: " + ex.Message);
                }
            }
        }
    }
}