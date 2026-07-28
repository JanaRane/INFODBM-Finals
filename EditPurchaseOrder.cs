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
    public partial class EditPurchaseOrder : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        public int OrderId { get; set; }

        private DataTable _lines;
        private bool _isPending = false;

        public EditPurchaseOrder()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                SetupLinesTable();
                LoadProducts();
                LoadOrderHeader();
                LoadExistingLines();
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

        private void LoadOrderHeader()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT c.CompanyName, o.OrderDate, s.StatusName " +
                "FROM dbo.Orders o " +
                "JOIN dbo.Contacts c ON o.ContactID = c.ContactID " +
                "JOIN dbo.Status s ON o.Status = s.StatusID " +
                "WHERE o.OID = @oid", conn))
            {
                cmd.Parameters.Add("@oid", SqlDbType.Int).Value = OrderId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblSupplierValue.Text = reader["CompanyName"].ToString();
                        lblDateValue.Text = Convert.ToDateTime(reader["OrderDate"]).ToShortDateString();
                        string status = reader["StatusName"].ToString();
                        lblStatusValue.Text = status;
                        _isPending = (status == "pending");
                    }
                }
            }

            if (!_isPending)
            {
                lblStatusValue.Text += "  (not editable — only pending orders can be changed)";
                cmbProduct.Enabled = false;
                numQty.Enabled = false;
                btnAddLine.Enabled = false;
                btnRemoveLine.Enabled = false;
                btnSave.Enabled = false;
            }
        }

        private void LoadExistingLines()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT od.ProductID, p.ProductCode AS ProductName, od.Qty " +
                "FROM dbo.OrderDetails od " +
                "JOIN dbo.Products p ON od.ProductID = p.ProductID " +
                "WHERE od.OID = @oid", conn))
            {
                cmd.Parameters.Add("@oid", SqlDbType.Int).Value = OrderId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        _lines.Rows.Add(
                            reader["ProductID"],
                            reader["ProductName"].ToString(),
                            reader["Qty"]);
                    }
                }
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblClientValue_Click(object sender, EventArgs e)
        {

        }

        private void EditPurchaseOrder_Load(object sender, EventArgs e)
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
            if (!_isPending) { MessageBox.Show("This order cannot be edited."); return; }
            if (_lines.Rows.Count == 0) { MessageBox.Show("An order needs at least one line."); return; }

            var tvp = new DataTable();
            tvp.Columns.Add("ProductID", typeof(int));
            tvp.Columns.Add("Qty", typeof(int));
            foreach (DataRow r in _lines.Rows)
                tvp.Rows.Add(r["ProductID"], r["Qty"]);

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_EditOrderLines", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OID", SqlDbType.Int).Value = OrderId;
                cmd.Parameters.Add("@OrderType", SqlDbType.Int).Value = 1;

                var linesParam = cmd.Parameters.AddWithValue("@Lines", tvp);
                linesParam.SqlDbType = SqlDbType.Structured;
                linesParam.TypeName = "dbo.OrderLineType";

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order updated.");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not update order: " + ex.Message);
                }
            }
        }
    }
}
