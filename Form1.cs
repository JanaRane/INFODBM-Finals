using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class Form1 : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        private DataTable _lines;
        public Form1()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                SetupProductFilter();
                SetupSupplierFilter();
                SetupClientFilter();
                SetupOrderFilter();
                SetupPurchaseOrderFilter();
                LoadProducts();
                LoadSuppliers();
                LoadClients();
                LoadReportList();
                LoadOrders();
                LoadPurchaseOrders();
                LoadPurchaseReturns();
                LoadSalesReturns();
                LoadUsers();
                SetupStatusPickers();
                SetupUserFilter();
                LoadAuditLog();

                ApplyPermissions();
            };

        }
        private int GetSelectedSalesReturnId()
        {
            if (dgvSalesReturns.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvSalesReturns.CurrentRow.Cells["RID"].Value);
        }

        private int GetSelectedPurchaseReturnId()
        {
            if (dgvPurchaseReturns.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvPurchaseReturns.CurrentRow.Cells["RID"].Value);
        }
        private void LoadAuditLog()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT a.AuditID, u.Username, a.ActionType, a.EntityName, " +
                "a.EntityID, a.ActionDate, a.Details " +
                "FROM dbo.AuditLog a " +
                "LEFT JOIN dbo.Users u ON a.UserID = u.UserID " +
                "ORDER BY a.ActionDate DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                dgvAuditLog.DataSource = table;
            }
        }
        private void SetupStatusPickers()
        {
            string[] statuses = { "pending", "complete", "cancel" };

            cmbSetStatusSO.Items.Clear();
            cmbSetStatusSO.Items.AddRange(statuses);
            cmbSetStatusSO.SelectedIndex = 0;

            cmbSetStatusPO.Items.Clear();
            cmbSetStatusPO.Items.AddRange(statuses);
            cmbSetStatusPO.SelectedIndex = 0;
        }
        private void SetupUserFilter()
        {
            cmbFilterUser.Items.Clear();
            cmbFilterUser.Items.Add("Active");
            cmbFilterUser.Items.Add("Inactive");
            cmbFilterUser.Items.Add("All");
            cmbFilterUser.SelectedIndex = 0;
        }
        private void SetupPurchaseOrderFilter()
        {
            cmbFilterPO.Items.Clear();
            cmbFilterPO.Items.Add("All");
            cmbFilterPO.Items.Add("pending");
            cmbFilterPO.Items.Add("complete");
            cmbFilterPO.Items.Add("cancel");
            cmbFilterPO.SelectedIndex = 0;
        }

        private void SetupOrderFilter()
        {
            cmbFilterOrder.Items.Clear();
            cmbFilterOrder.Items.Add("All");
            cmbFilterOrder.Items.Add("pending");
            cmbFilterOrder.Items.Add("complete");
            cmbFilterOrder.Items.Add("cancel");
            cmbFilterOrder.SelectedIndex = 0;
        }

        private void SetupClientFilter()
        {
            cmbFilterClient.Items.Clear();
            cmbFilterClient.Items.Add("Active");
            cmbFilterClient.Items.Add("Inactive");
            cmbFilterClient.Items.Add("All");
            cmbFilterClient.SelectedIndex = 0;
        }
        private void SetupSupplierFilter()
        {
            cmbFilterSupplier.Items.Clear();
            cmbFilterSupplier.Items.Add("Active");
            cmbFilterSupplier.Items.Add("Inactive");
            cmbFilterSupplier.Items.Add("All");
            cmbFilterSupplier.SelectedIndex = 0;
        }
        private void SetupProductFilter()
        {
            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("Active");
            cmbFilter.Items.Add("Inactive");
            cmbFilter.Items.Add("All");
            cmbFilter.SelectedIndex = 0;
        }
        private void LoadUsers()
        {
            string where;
            switch (cmbFilterUser.SelectedItem?.ToString())
            {
                case "Inactive": where = "WHERE u.IsActive = 0"; break;
                case "All": where = ""; break;
                default: where = "WHERE u.IsActive = 1"; break;
            }
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT u.UserID, u.Username, r.RoleName, u.IsActive " +
                "FROM dbo.Users u JOIN dbo.Roles r ON u.RoleID = r.RoleID " +
                where + " ORDER BY u.Username", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                dgvUsers.DataSource = table;
            }
        }
        private int GetSelectedUserId()
        {
            if (dgvUsers.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
        }

        private void LoadSalesReturns()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.vw_SalesReturnsList ORDER BY RID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                dgvSalesReturns.DataSource = t;
            }
        }
        private void LoadPurchaseReturns()
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.vw_PurchaseReturnsList ORDER BY RID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                dgvPurchaseReturns.DataSource = t;
            }
        }
        private void LoadPurchaseOrders()
        {
            string statusFilter = "";
            string chosen = cmbFilterPO.SelectedItem?.ToString();
            if (chosen != null && chosen != "All")
                statusFilter = "WHERE Status = @status";
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.vw_PurchaseOrdersList " + statusFilter + " ORDER BY OID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                if (statusFilter != "")
                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = chosen;
                var t = new DataTable();
                adapter.Fill(t);
                dgvPurchaseOrders.DataSource = t;
            }
        }
        private void LoadOrders()
        {
            string statusFilter = "";
            string chosen = cmbFilterOrder.SelectedItem?.ToString();
            if (chosen != null && chosen != "All")
                statusFilter = "WHERE Status = @status";

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.vw_SalesOrdersList " + statusFilter + " ORDER BY OID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                if (statusFilter != "")
                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = chosen;

                var t = new DataTable();
                adapter.Fill(t);
                dgvOrders.DataSource = t;
            }
        }
        private void LoadReportList()
        {
            cmbReport.Items.Clear();
            cmbReport.Items.Add("Monthly Revenue");
            cmbReport.Items.Add("Units Sold By Product");
            cmbReport.Items.Add("Top Selling Products");
            cmbReport.Items.Add("Sales By Client");
            cmbReport.Items.Add("Purchases By Supplier");
            cmbReport.SelectedIndex = 0;
        }
        private void LoadClients()
        {
            string where;
            switch (cmbFilterClient.SelectedItem?.ToString())
            {
                case "Inactive": where = "AND IsActive = 0"; break;
                case "All": where = ""; break;
                default: where = "AND IsActive = 1"; break;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ContactID, CompanyName, ContactPerson, ContactNumber, Email, IsActive " +
                "FROM dbo.Contacts WHERE ContactType = 1 " + where + " ORDER BY CompanyName", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                dgvClients.DataSource = t;
            }
        }
        private void LoadProducts()
        {
            string where;
            switch (cmbFilter.SelectedItem?.ToString())
            {
                case "Inactive": where = "WHERE p.IsActive = 0"; break;
                case "All": where = ""; break;
                default: where = "WHERE p.IsActive = 1"; break;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT p.ProductID, p.ProductCode, p.Description, c.CategoryName, " +
                "p.Unit, p.Stocks, p.UnitCost, p.UnitPrice, p.IsActive " +
                "FROM dbo.Products p " +
                "LEFT JOIN dbo.Categories c ON p.CategoryID = c.CategoryID " +
                where + " ORDER BY p.ProductCode", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                dgvProducts.DataSource = table;
            }
        }
        private void LoadSuppliers()
        {
            string where;
            switch (cmbFilterSupplier.SelectedItem?.ToString())
            {
                case "Inactive": where = "AND IsActive = 0"; break;
                case "All": where = ""; break;
                default: where = "AND IsActive = 1"; break;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ContactID, CompanyName, ContactPerson, ContactNumber, Email, IsActive " +
                "FROM dbo.Contacts WHERE ContactType = 2 " + where + " ORDER BY CompanyName", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var t = new DataTable();
                adapter.Fill(t);
                dgvSuppliers.DataSource = t;
            }
        }
        private void ApplyPermissions()
        {
            if (CurrentUser.IsAdmin)
                return;
            //SetProductPrices(admin Only)
            btnSetPrice.Enabled = false;

            if (tabControl1.TabPages.Contains(tabAuditLog))
                tabControl1.TabPages.Remove(tabAuditLog);

            //Deactivate/Reactivate (admin only)
            btnDeactivateProduct.Enabled = false;
            btnReactivateProduct.Enabled = false;
            btnDeactivateSupplier.Enabled = false;
            btnReactivateSupplier.Enabled = false;
            btnDeactivateClient.Enabled = false;
            btnReactivateClient.Enabled = false;

            // User management (admin only)
            btnAddUser.Enabled  = false;
            btnEditUser.Enabled = false;
            btnDeactivateUser.Enabled = false;
            btnReactivateUser.Enabled = false;
            btnAdjustStock.Enabled = false;
        }
        private void addProductBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddProduct())
            {
                f.ShowDialog();
            }
            LoadProducts();
        }

        private void editProductBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == -1) { MessageBox.Show("Select a product first."); return; }

            using (var f = new EditProduct())
            {
                f.ProductId = id;
                f.ShowDialog();
            }
            LoadProducts();
        }

        private void addSupplierBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddSupplier())
            {
                f.ShowDialog();
            }
            LoadSuppliers();
        }
        private int GetSelectedSupplierId()
        {
            if (dgvSuppliers.CurrentRow == null)
                return -1;

            return Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["ContactID"].Value);
        }
        private void editSupplierBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedSupplierId();
            if (id == -1) { MessageBox.Show("Select a supplier first."); return; }

            using (var f = new EditSupplier())
            {
                f. ContactId = id;
                f.ShowDialog();
            }
            LoadSuppliers();
        }

        private void addClientBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddClient())
            {
                f.ShowDialog();
            }
            LoadClients();
        }

        private void editClientBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedClientId();
            if (id == -1) { MessageBox.Show("Select a client first."); return; }

            using (var f = new EditClient())
            {
                f.ContactId = id;
                f.ShowDialog();
            }
            LoadClients();
        }

        private void addPurchaseOrderBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddPurchaseOrder())
            {
                f.ShowDialog();
            }
            LoadPurchaseOrders();
        }
        private int GetSelectedPurchaseOrderId()
        {
            if (dgvPurchaseOrders.CurrentRow == null)
                return -1;

            return Convert.ToInt32(dgvPurchaseOrders.CurrentRow.Cells["OID"].Value);
        }

        private void editPurchaseOrderBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedPurchaseOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }

            using (var f = new EditPurchaseOrder())
            {
                f.OrderId = id;
                f.ShowDialog();
            }
            LoadPurchaseOrders();
        }

        private void addSalesOrderBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddSalesOrder())
            {
                f.ShowDialog();
            }
            LoadOrders();
        }

        private void editSalesOrderBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }

            using (var f = new EditSalesOrder())
            {
                f.OrderId = id;
                f.ShowDialog();
            }
            LoadOrders();
        }

        private void addPurchaseReturnBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddPurchaseReturns())
            {
                f.ShowDialog();
            }
            LoadPurchaseReturns();
        }

        private void editPurchaseReturnBtn_Click(object sender, EventArgs e)
        {

        }

        private void addSalesReturnBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddSalesReturn())
            {
                f.ShowDialog();
            }
            LoadSalesReturns();
        }

        private void editSalesReturnBtn_Click(object sender, EventArgs e)
        {

        }

        private void setProductPriceBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == -1) { MessageBox.Show("Select a product first."); return; }

            using (var f = new SetProductPrice())
            {
                f.ProductId = id;
                f.ShowDialog();
            }
            LoadProducts();
        }

        private void addUserBtn_Click(object sender, EventArgs e)
        {
            using (var f = new AddUser())
            {
                f.ShowDialog();
            }
            LoadUsers();
        }

        private void editUserBtn_Click(object sender, EventArgs e)
        {
            int id = GetSelectedUserId();
            if (id == -1) { MessageBox.Show("Select a user first."); return; }

            using (var f = new EditUser())
            {
                f.TargetUserId = id;
                f.ShowDialog();
            }
            LoadUsers();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT * FROM dbo.fn_SearchProducts(@keyword)", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@keyword", SqlDbType.NVarChar, 100).Value = txtSearch.Text.Trim();

                var table = new DataTable();
                adapter.Fill(table);
                dgvProducts.DataSource = table;
            }
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private int GetSelectedProductId()
        {
            if (dgvProducts.CurrentRow == null)
                return -1;

            return Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
        }

        private void btnDeactivateProduct_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == -1) { MessageBox.Show("Select a product first."); return; }

            var confirm = MessageBox.Show("Deactivate this product?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_DeactivateProduct", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = id;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadProducts();
        }

        private void supplierDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearchSupplier_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearchSupplier_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ContactID, CompanyName, ContactPerson, ContactNumber, Email " +
                "FROM dbo.Contacts " +
                "WHERE ContactType = 2 AND IsActive = 1 " +
                "AND (CompanyName LIKE '%' + @kw + '%' OR ContactPerson LIKE '%' + @kw + '%')", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = txtSearchSupplier.Text.Trim();

                var table = new DataTable();
                adapter.Fill(table);
                dgvSuppliers.DataSource = table;
            }
        }

        private void btnDeactivateSupplier_Click(object sender, EventArgs e)
        {
            int id = GetSelectedSupplierId();
            if (id == -1) { MessageBox.Show("Select a supplier first."); return; }

            var confirm = MessageBox.Show("Deactivate this supplier?", "Confirm",
                                          MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_DeactiveContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ContactID", SqlDbType.Int).Value = id;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadSuppliers();
        }

        private void btnSearchClient_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT ContactID, CompanyName, ContactPerson, ContactNumber, Email " +
                "FROM dbo.Contacts " +
                "WHERE ContactType = 1 AND IsActive = 1 " +
                "AND (CompanyName LIKE '%' + @kw + '%' OR ContactPerson LIKE '%' + @kw + '%')", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = txtSearchClient.Text.Trim();

                var table = new DataTable();
                adapter.Fill(table);
                dgvClients.DataSource = table;
            }
        }
        private int GetSelectedClientId()
        {
            if (dgvClients.CurrentRow == null)
                return -1;

            return Convert.ToInt32(dgvClients.CurrentRow.Cells["ContactID"].Value);
        }
        private void btnDeactivateClient_Click(object sender, EventArgs e)
        {
            int id = GetSelectedClientId();
            if (id == -1) { MessageBox.Show("Select a client first."); return; }

            var confirm = MessageBox.Show("Deactivate this client?", "Confirm",
                                          MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_DeactiveContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ContactID", SqlDbType.Int).Value = id;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadClients();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("'Date from' cannot be after 'Date to'.");
                return;
            }

            string proc;
            switch (cmbReport.SelectedItem.ToString())
            {
                case "Monthly Revenue": proc = "dbo.sp_ReportMonthlyRevenue"; break;
                case "Units Sold By Product": proc = "dbo.sp_ReportUnitsSoldByProduct"; break;
                case "Top Selling Products": proc = "dbo.sp_ReportTopSellingProducts"; break;
                case "Sales By Client": proc = "dbo.sp_ReportSalesByClient"; break;
                case "Purchases By Supplier": proc = "dbo.sp_ReportPurchasesBySupplier"; break;
                default:
                    MessageBox.Show("Pick a report first.");
                    return;
            }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(proc, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@From", SqlDbType.Date).Value = dtpFrom.Value.Date;
                cmd.Parameters.Add("@To", SqlDbType.Date).Value = dtpTo.Value.Date;

                try
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvReport.DataSource = table;

                    if (table.Rows.Count == 0)
                        MessageBox.Show("No data for that date range.");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Report error: " + ex.Message);
                }
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtSearchOrder_TextChanged(object sender, EventArgs e)
        {

        }
        private int GetSelectedOrderId()
        {
            if (dgvOrders.CurrentRow == null)
                return -1;

            return Convert.ToInt32(dgvOrders.CurrentRow.Cells["OID"].Value);
        }
        private void btnDeleteSalesOrder_Click(object sender, EventArgs e)
        {
            int id = GetSelectedOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }

            var confirm = MessageBox.Show("Cancel this sales order?", "Confirm",
                                          MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateOrderStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OID", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@OderType", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@StatusName", SqlDbType.NVarChar, 20).Value = "cancel";

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadOrders();
        }

        private void cmbFilterOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void txtSearchPO_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearchPO_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT o.OID, c.CompanyName AS Supplier, o.OrderDate, s.StatusName AS Status " +
                "FROM dbo.Orders o " +
                "JOIN dbo.Contacts c ON o.ContactID = c.ContactID " +
                "JOIN dbo.Status s ON o.Status = s.StatusID " +
                "WHERE o.OrderType = 1 " +
                "AND c.CompanyName LIKE '%' + @kw + '%' " +
                "ORDER BY o.OID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = txtSearchPO.Text.Trim();

                var table = new DataTable();
                adapter.Fill(table);
                dgvPurchaseOrders.DataSource = table;
            }
        }

        private void btnDeletePurchaseOrder_Click(object sender, EventArgs e)
        {
            int id = GetSelectedPurchaseOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }

            var confirm = MessageBox.Show("Cancel this purchase order?", "Confirm",
                                          MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateOrderStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OID", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@OderType", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@StatusName", SqlDbType.NVarChar, 20).Value = "cancel";

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadPurchaseOrders();
        }

        private void btnSearchOrder_Click(object sender, EventArgs e)
        {
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand(
                "SELECT o.OID, c.CompanyName AS Client, o.OrderDate, s.StatusName AS Status " +
                "FROM dbo.Orders o " +
                "JOIN dbo.Contacts c ON o.ContactID = c.ContactID " +
                "JOIN dbo.Status s ON o.Status = s.StatusID " +
                "WHERE o.OrderType = 2 " +
                "AND c.CompanyName LIKE '%' + @kw + '%' " +
                "ORDER BY o.OID DESC", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = txtSearchOrder.Text.Trim();

                var table = new DataTable();
                adapter.Fill(table);
                dgvOrders.DataSource = table;
            }
        }

        private void salesOrdersTab_Click(object sender, EventArgs e)
        {

        }

        private void searchPurchaseReturnBtn_Click(object sender, EventArgs e)
        {

        }

        private void purchaseReturnsTab_Click(object sender, EventArgs e)
        {

        }

        private void searchSalesReturnBtn_Click(object sender, EventArgs e)
        {

        }

        private void salesReturnsTab_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var f = new AddCategory())
            {
                f.ShowDialog();
            }
        }

        private void btnReactivateProduct_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == -1) { MessageBox.Show("Select a product first."); return; }
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_ReactivateProduct", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = id;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadProducts();
        }

        private void cmbFilterClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void cmbFilterPO_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPurchaseOrders();
        }

        private void suppliersTab_Click(object sender, EventArgs e)
        {

        }

        private void cmbFilterSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void btnReactivateSupplier_Click(object sender, EventArgs e)
        {
            int id = GetSelectedSupplierId();
            if (id == -1) { MessageBox.Show("Select a supplier first."); return; }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_ReactivateContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ContactID", SqlDbType.Int).Value = id;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadSuppliers();
        }

        private void btnReactivateClient_Click(object sender, EventArgs e)
        {
            int id = GetSelectedClientId();
            if (id == -1) { MessageBox.Show("Select a client first."); return; }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_ReactivateContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ContactID", SqlDbType.Int).Value = id;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadClients();
        }

        private void btnDeactivateUser_Click(object sender, EventArgs e)
        {
            int id = GetSelectedUserId();
            if (id == -1) { MessageBox.Show("Select a user first."); return; }
            if (id == CurrentUser.UserId)
            {
                MessageBox.Show("You can't deactivate your own account while logged in.");
                return;
            }
            var confirm = MessageBox.Show("Deactivate this user?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_DeactivateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TargetUserID", SqlDbType.Int).Value = id;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadUsers();
        }

        private void cmbFilterUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnReactivateUser_Click(object sender, EventArgs e)
        {
            int id = GetSelectedUserId();
            if (id == -1) { MessageBox.Show("Select a user first."); return; }

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_ReactivateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TargetUserID", SqlDbType.Int).Value = id;

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadUsers();
        }

        private void btnSetStatusPO_Click(object sender, EventArgs e)
        {
            int id = GetSelectedPurchaseOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }
            string newStatus = cmbSetStatusPO.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(newStatus)) { MessageBox.Show("Pick a status."); return; }
            var confirm = MessageBox.Show(
                "Set order #" + id + " to '" + newStatus + "'?", "Confirm",
                MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;
            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateOrderStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OID", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@OderType", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@StatusName", SqlDbType.NVarChar, 20).Value = newStatus;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadPurchaseOrders();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSetStatusSO_Click(object sender, EventArgs e)
        {
            int id = GetSelectedOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }
            string newStatus = cmbSetStatusSO.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(newStatus)) { MessageBox.Show("Pick a status."); return; }
            var confirm = MessageBox.Show(
                "Set order #" + id + " to '" + newStatus + "'?", "Confirm",
                MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("dbo.sp_UpdateOrderStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OID", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@OderType", SqlDbType.Int).Value = 2;
                cmd.Parameters.Add("@StatusName", SqlDbType.NVarChar, 20).Value = newStatus;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            LoadOrders();
        }

        private void btnAdjustStock_Click(object sender, EventArgs e)
        {
            using (var f = new AdjustStock())
            {
                f.ShowDialog();
            }
            LoadProducts();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRefreshAudit_Click(object sender, EventArgs e)
        {
            LoadAuditLog();
        }

        private void btnViewOrderDetails_Click(object sender, EventArgs e)
        {
            int id = GetSelectedPurchaseOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }

            using (var f = new OrderDetailsView())
            {
                f.OrderId = id;
                f.ShowDialog();
            }
        }

        private void btnShowOrderDetails_Click(object sender, EventArgs e)
        {
            int id = GetSelectedOrderId();
            if (id == -1) { MessageBox.Show("Select an order first."); return; }

            using (var f = new OrderDetailsView())
            {
                f.OrderId = id;
                f.ShowDialog();
            }
        }

        private void btnViewPurchaseReturnDetails_Click(object sender, EventArgs e)
        {
            int id = GetSelectedPurchaseReturnId();
            if (id == -1) { MessageBox.Show("Select a return first."); return; }

            using (var f = new ReturnDetailsView())
            {
                f.ReturnId = id;
                f.ShowDialog();
            }
        }

        private void btnSalesReturnDetails_Click(object sender, EventArgs e)
        {
            int id = GetSelectedSalesReturnId();
            if (id == -1) { MessageBox.Show("Select a return first."); return; }

            using (var f = new ReturnDetailsView())
            {
                f.ReturnId = id;
                f.ShowDialog();
            }
        }
    }
}
