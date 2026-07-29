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
    public partial class AddPurchaseReturns : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        private DataTable _lines;
        private int _loadedOrderId = -1;
        public AddPurchaseReturns()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                SetupLinesTable();
                LoadCompletedPurchaseOrders();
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
        private void LoadCompletedPurchaseOrders()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT o.OID, c.CompanyName + ' - PO#' + CAST(o.OID AS VARCHAR) AS Label " +
                "FROM dbo.Orders o " +
                "JOIN dbo.Contacts c ON o.ContactID = c.ContactID " +
                "JOIN dbo.Status s ON o.Status = s.StatusID " +
                "WHERE o.OrderType = 1 AND s.StatusName = 'complete' " +
                "ORDER BY o.OID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                cmbOrder.DataSource = t;
                cmbOrder.DisplayMember = "Label";
                cmbOrder.ValueMember = "OID";
                cmbOrder.SelectedIndex = -1;
            }
        }
        private int GetReturnableQty(int oid, int productId)
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT od.Qty - ISNULL(SUM(rd.Qty), 0) " +
                "FROM dbo.OrderDetails od " +
                "LEFT JOIN dbo.ReturnDetails rd ON rd.ProductID = od.ProductID " +
                "    AND rd.RID IN (SELECT RID FROM dbo.Returns WHERE OID = @oid) " +
                "WHERE od.OID = @oid AND od.ProductID = @pid GROUP BY od.Qty", conn))
            {
                cmd.Parameters.Add("@oid", SqlDbType.Int).Value = oid;
                cmd.Parameters.Add("@pid", SqlDbType.Int).Value = productId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }
        }
        private void cmbOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOrder.SelectedIndex == -1) return;
            int oid;
            if (cmbOrder.SelectedValue is int i)
                oid = i;
            else if (cmbOrder.SelectedValue is DataRowView drv)
                oid = Convert.ToInt32(drv["OID"]);
            else
                return;
            if (oid == _loadedOrderId) return;
            _loadedOrderId = oid;
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT od.ProductID, p.ProductCode FROM dbo.OrderDetails od " +
                "JOIN dbo.Products p ON od.ProductID = p.ProductID " +
                "WHERE od.OID = @oid", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@oid", SqlDbType.Int).Value = oid;
                var t = new DataTable();
                adapter.Fill(t);
                cmbProduct.DataSource = t;
                cmbProduct.DisplayMember = "ProductCode";
                cmbProduct.ValueMember = "ProductID";
                cmbProduct.SelectedIndex = -1;
            }
            _lines.Clear();
        }
        private void saveBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dtpOrderDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void AddPurchaseReturns_Load(object sender, EventArgs e)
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
            int oid;
            if (cmbOrder.SelectedValue is int i) oid = i;
            else if (cmbOrder.SelectedValue is DataRowView drv) oid = Convert.ToInt32(drv["OID"]);
            else { MessageBox.Show("Select an order first."); return; }

            int returnable = GetReturnableQty(oid, productId);
            if ((int)numQty.Value > returnable)
            {
                MessageBox.Show("You can only return " + returnable +
                                " of this product (the rest was already returned or not ordered).");
                return;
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
            if (cmbOrder.SelectedIndex == -1) { MessageBox.Show("Select the purchase order being returned."); return; }
            if (_lines.Rows.Count == 0) { MessageBox.Show("Add at least one line to return."); return; }
            var tvp = new DataTable();
            tvp.Columns.Add("ProductID", typeof(int));
            tvp.Columns.Add("Qty", typeof(int));
            tvp.Columns.Add("Resellable", typeof(bool));
            foreach (DataRow r in _lines.Rows)
                tvp.Rows.Add(r["ProductID"], r["Qty"], true);

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_CreateReturn", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OID", SqlDbType.Int).Value = Convert.ToInt32(cmbOrder.SelectedValue);
                cmd.Parameters.Add("@ReturnType", SqlDbType.Int).Value = 1;
                var linesParam = cmd.Parameters.AddWithValue("@Lines", tvp);
                linesParam.SqlDbType = SqlDbType.Structured;
                linesParam.TypeName = "dbo.ReturnLineType";

                try
                {
                    conn.Open();
                    object newRid = cmd.ExecuteScalar();
                    MessageBox.Show("Purchase return created. RID: " + newRid);
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Could not create return: " + ex.Message);
                }
            }
        }

        private void dgvLines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
