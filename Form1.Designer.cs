namespace INFODBM_Finals
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.productsTab = new System.Windows.Forms.TabPage();
            this.btnReactivateProduct = new System.Windows.Forms.Button();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.btnSetPrice = new System.Windows.Forms.Button();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.btnDeactivateProduct = new System.Windows.Forms.Button();
            this.btnEditProduct = new System.Windows.Forms.Button();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.suppliersTab = new System.Windows.Forms.TabPage();
            this.btnReactivateSupplier = new System.Windows.Forms.Button();
            this.cmbFilterSupplier = new System.Windows.Forms.ComboBox();
            this.btnDeactivateSupplier = new System.Windows.Forms.Button();
            this.btnEditSupplier = new System.Windows.Forms.Button();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.btnSearchSupplier = new System.Windows.Forms.Button();
            this.txtSearchSupplier = new System.Windows.Forms.TextBox();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.clientsTab = new System.Windows.Forms.TabPage();
            this.btnReactivateClient = new System.Windows.Forms.Button();
            this.cmbFilterClient = new System.Windows.Forms.ComboBox();
            this.btnDeactivateClient = new System.Windows.Forms.Button();
            this.btnEditClient = new System.Windows.Forms.Button();
            this.btnAddClient = new System.Windows.Forms.Button();
            this.btnSearchClient = new System.Windows.Forms.Button();
            this.txtSearchClient = new System.Windows.Forms.TextBox();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.purchaseOrdersTab = new System.Windows.Forms.TabPage();
            this.cmbSetStatusPO = new System.Windows.Forms.ComboBox();
            this.btnSetStatusPO = new System.Windows.Forms.Button();
            this.cmbFilterPO = new System.Windows.Forms.ComboBox();
            this.btnDeletePurchaseOrder = new System.Windows.Forms.Button();
            this.btnEditPurchaseOrder = new System.Windows.Forms.Button();
            this.btnPurchaseOrder = new System.Windows.Forms.Button();
            this.btnSearchPO = new System.Windows.Forms.Button();
            this.txtSearchPO = new System.Windows.Forms.TextBox();
            this.dgvPurchaseOrders = new System.Windows.Forms.DataGridView();
            this.salesOrdersTab = new System.Windows.Forms.TabPage();
            this.btnSetStatusSO = new System.Windows.Forms.Button();
            this.cmbSetStatusSO = new System.Windows.Forms.ComboBox();
            this.cmbFilterOrder = new System.Windows.Forms.ComboBox();
            this.btnDeleteSalesOrder = new System.Windows.Forms.Button();
            this.btnEditSalesOrder = new System.Windows.Forms.Button();
            this.btnAddSalesOrder = new System.Windows.Forms.Button();
            this.btnSearchOrder = new System.Windows.Forms.Button();
            this.txtSearchOrder = new System.Windows.Forms.TextBox();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.purchaseReturnsTab = new System.Windows.Forms.TabPage();
            this.btnAddPurchaseReturn = new System.Windows.Forms.Button();
            this.btnSearchPR = new System.Windows.Forms.Button();
            this.txtSearchPR = new System.Windows.Forms.TextBox();
            this.dgvPurchaseReturns = new System.Windows.Forms.DataGridView();
            this.salesReturnsTab = new System.Windows.Forms.TabPage();
            this.btnAddSalesReturn = new System.Windows.Forms.Button();
            this.btnSearchSR = new System.Windows.Forms.Button();
            this.txtSearchSR = new System.Windows.Forms.TextBox();
            this.dgvSalesReturns = new System.Windows.Forms.DataGridView();
            this.reportsTab = new System.Windows.Forms.TabPage();
            this.cmbReport = new System.Windows.Forms.ComboBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.usersTab = new System.Windows.Forms.TabPage();
            this.btnReactivateUser = new System.Windows.Forms.Button();
            this.cmbFilterUser = new System.Windows.Forms.ComboBox();
            this.btnDeactivateUser = new System.Windows.Forms.Button();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnSearchUser = new System.Windows.Forms.Button();
            this.txtSearchUser = new System.Windows.Forms.TextBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.btnAdjustStock = new System.Windows.Forms.Button();
            this.tabAuditLog = new System.Windows.Forms.TabPage();
            this.dgvAuditLog = new System.Windows.Forms.DataGridView();
            this.btnRefreshAudit = new System.Windows.Forms.Button();
            this.btnViewPODetails = new System.Windows.Forms.Button();
            this.btnShowOrderDetails = new System.Windows.Forms.Button();
            this.btnViewPurchaseReturnDetails = new System.Windows.Forms.Button();
            this.btnSalesReturnDetails = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.productsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.suppliersTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.clientsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.purchaseOrdersTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseOrders)).BeginInit();
            this.salesOrdersTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.purchaseReturnsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseReturns)).BeginInit();
            this.salesReturnsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReturns)).BeginInit();
            this.reportsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.usersTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabAuditLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLog)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.productsTab);
            this.tabControl1.Controls.Add(this.suppliersTab);
            this.tabControl1.Controls.Add(this.clientsTab);
            this.tabControl1.Controls.Add(this.purchaseOrdersTab);
            this.tabControl1.Controls.Add(this.salesOrdersTab);
            this.tabControl1.Controls.Add(this.purchaseReturnsTab);
            this.tabControl1.Controls.Add(this.salesReturnsTab);
            this.tabControl1.Controls.Add(this.reportsTab);
            this.tabControl1.Controls.Add(this.usersTab);
            this.tabControl1.Controls.Add(this.tabAuditLog);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(18, 22);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(730, 499);
            this.tabControl1.TabIndex = 0;
            // 
            // productsTab
            // 
            this.productsTab.Controls.Add(this.btnAdjustStock);
            this.productsTab.Controls.Add(this.btnReactivateProduct);
            this.productsTab.Controls.Add(this.btnAddCategory);
            this.productsTab.Controls.Add(this.btnSetPrice);
            this.productsTab.Controls.Add(this.cmbFilter);
            this.productsTab.Controls.Add(this.btnDeactivateProduct);
            this.productsTab.Controls.Add(this.btnEditProduct);
            this.productsTab.Controls.Add(this.btnAddProduct);
            this.productsTab.Controls.Add(this.btnSearch);
            this.productsTab.Controls.Add(this.txtSearch);
            this.productsTab.Controls.Add(this.dgvProducts);
            this.productsTab.Location = new System.Drawing.Point(4, 46);
            this.productsTab.Margin = new System.Windows.Forms.Padding(2);
            this.productsTab.Name = "productsTab";
            this.productsTab.Padding = new System.Windows.Forms.Padding(2);
            this.productsTab.Size = new System.Drawing.Size(722, 449);
            this.productsTab.TabIndex = 0;
            this.productsTab.Text = "Products";
            this.productsTab.UseVisualStyleBackColor = true;
            // 
            // btnReactivateProduct
            // 
            this.btnReactivateProduct.Location = new System.Drawing.Point(458, 423);
            this.btnReactivateProduct.Margin = new System.Windows.Forms.Padding(2);
            this.btnReactivateProduct.Name = "btnReactivateProduct";
            this.btnReactivateProduct.Size = new System.Drawing.Size(136, 32);
            this.btnReactivateProduct.TabIndex = 22;
            this.btnReactivateProduct.Text = "Reactivate Product";
            this.btnReactivateProduct.UseVisualStyleBackColor = true;
            this.btnReactivateProduct.Click += new System.EventHandler(this.btnReactivateProduct_Click);
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.Location = new System.Drawing.Point(123, 423);
            this.btnAddCategory.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(129, 32);
            this.btnAddCategory.TabIndex = 24;
            this.btnAddCategory.Text = "Add Category";
            this.btnAddCategory.UseVisualStyleBackColor = true;
            this.btnAddCategory.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSetPrice
            // 
            this.btnSetPrice.Location = new System.Drawing.Point(210, 387);
            this.btnSetPrice.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetPrice.Name = "btnSetPrice";
            this.btnSetPrice.Size = new System.Drawing.Size(129, 32);
            this.btnSetPrice.TabIndex = 23;
            this.btnSetPrice.Text = "Set Product Price";
            this.btnSetPrice.UseVisualStyleBackColor = true;
            this.btnSetPrice.Click += new System.EventHandler(this.setProductPriceBtn_Click);
            // 
            // cmbFilter
            // 
            this.cmbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Location = new System.Drawing.Point(567, 41);
            this.cmbFilter.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(137, 21);
            this.cmbFilter.TabIndex = 22;
            this.cmbFilter.Text = "Filter";
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            // 
            // btnDeactivateProduct
            // 
            this.btnDeactivateProduct.Location = new System.Drawing.Point(552, 387);
            this.btnDeactivateProduct.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeactivateProduct.Name = "btnDeactivateProduct";
            this.btnDeactivateProduct.Size = new System.Drawing.Size(136, 32);
            this.btnDeactivateProduct.TabIndex = 21;
            this.btnDeactivateProduct.Text = "Deactivate Product";
            this.btnDeactivateProduct.UseVisualStyleBackColor = true;
            this.btnDeactivateProduct.Click += new System.EventHandler(this.btnDeactivateProduct_Click);
            // 
            // btnEditProduct
            // 
            this.btnEditProduct.Location = new System.Drawing.Point(382, 387);
            this.btnEditProduct.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(129, 32);
            this.btnEditProduct.TabIndex = 20;
            this.btnEditProduct.Text = "Edit Product";
            this.btnEditProduct.UseVisualStyleBackColor = true;
            this.btnEditProduct.Click += new System.EventHandler(this.editProductBtn_Click);
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Location = new System.Drawing.Point(34, 387);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(129, 32);
            this.btnAddProduct.TabIndex = 19;
            this.btnAddProduct.Text = "Add Product";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.addProductBtn_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(312, 38);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(96, 20);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(17, 38);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(288, 23);
            this.txtSearch.TabIndex = 17;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(17, 72);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(2);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersWidth = 82;
            this.dgvProducts.RowTemplate.Height = 33;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(685, 302);
            this.dgvProducts.TabIndex = 16;
            // 
            // suppliersTab
            // 
            this.suppliersTab.Controls.Add(this.btnReactivateSupplier);
            this.suppliersTab.Controls.Add(this.cmbFilterSupplier);
            this.suppliersTab.Controls.Add(this.btnDeactivateSupplier);
            this.suppliersTab.Controls.Add(this.btnEditSupplier);
            this.suppliersTab.Controls.Add(this.btnAddSupplier);
            this.suppliersTab.Controls.Add(this.btnSearchSupplier);
            this.suppliersTab.Controls.Add(this.txtSearchSupplier);
            this.suppliersTab.Controls.Add(this.dgvSuppliers);
            this.suppliersTab.Location = new System.Drawing.Point(4, 25);
            this.suppliersTab.Margin = new System.Windows.Forms.Padding(2);
            this.suppliersTab.Name = "suppliersTab";
            this.suppliersTab.Padding = new System.Windows.Forms.Padding(2);
            this.suppliersTab.Size = new System.Drawing.Size(722, 470);
            this.suppliersTab.TabIndex = 1;
            this.suppliersTab.Text = "Suppliers";
            this.suppliersTab.UseVisualStyleBackColor = true;
            this.suppliersTab.Click += new System.EventHandler(this.suppliersTab_Click);
            // 
            // btnReactivateSupplier
            // 
            this.btnReactivateSupplier.Location = new System.Drawing.Point(552, 393);
            this.btnReactivateSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.btnReactivateSupplier.Name = "btnReactivateSupplier";
            this.btnReactivateSupplier.Size = new System.Drawing.Size(142, 32);
            this.btnReactivateSupplier.TabIndex = 30;
            this.btnReactivateSupplier.Text = "Reactivate Supplier";
            this.btnReactivateSupplier.UseVisualStyleBackColor = true;
            this.btnReactivateSupplier.Click += new System.EventHandler(this.btnReactivateSupplier_Click);
            // 
            // cmbFilterSupplier
            // 
            this.cmbFilterSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterSupplier.FormattingEnabled = true;
            this.cmbFilterSupplier.Location = new System.Drawing.Point(609, 41);
            this.cmbFilterSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterSupplier.Name = "cmbFilterSupplier";
            this.cmbFilterSupplier.Size = new System.Drawing.Size(96, 21);
            this.cmbFilterSupplier.TabIndex = 29;
            this.cmbFilterSupplier.Text = "Filter";
            this.cmbFilterSupplier.SelectedIndexChanged += new System.EventHandler(this.cmbFilterSupplier_SelectedIndexChanged);
            // 
            // btnDeactivateSupplier
            // 
            this.btnDeactivateSupplier.Location = new System.Drawing.Point(373, 393);
            this.btnDeactivateSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeactivateSupplier.Name = "btnDeactivateSupplier";
            this.btnDeactivateSupplier.Size = new System.Drawing.Size(142, 32);
            this.btnDeactivateSupplier.TabIndex = 28;
            this.btnDeactivateSupplier.Text = "Deactivate Supplier";
            this.btnDeactivateSupplier.UseVisualStyleBackColor = true;
            this.btnDeactivateSupplier.Click += new System.EventHandler(this.btnDeactivateSupplier_Click);
            // 
            // btnEditSupplier
            // 
            this.btnEditSupplier.Location = new System.Drawing.Point(203, 393);
            this.btnEditSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditSupplier.Name = "btnEditSupplier";
            this.btnEditSupplier.Size = new System.Drawing.Size(129, 32);
            this.btnEditSupplier.TabIndex = 27;
            this.btnEditSupplier.Text = "Edit Supplier";
            this.btnEditSupplier.UseVisualStyleBackColor = true;
            this.btnEditSupplier.Click += new System.EventHandler(this.editSupplierBtn_Click);
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.Location = new System.Drawing.Point(31, 393);
            this.btnAddSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(129, 32);
            this.btnAddSupplier.TabIndex = 26;
            this.btnAddSupplier.Text = "Add Supplier";
            this.btnAddSupplier.UseVisualStyleBackColor = true;
            this.btnAddSupplier.Click += new System.EventHandler(this.addSupplierBtn_Click);
            // 
            // btnSearchSupplier
            // 
            this.btnSearchSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchSupplier.Location = new System.Drawing.Point(312, 38);
            this.btnSearchSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchSupplier.Name = "btnSearchSupplier";
            this.btnSearchSupplier.Size = new System.Drawing.Size(96, 20);
            this.btnSearchSupplier.TabIndex = 25;
            this.btnSearchSupplier.Text = "Search";
            this.btnSearchSupplier.UseVisualStyleBackColor = true;
            this.btnSearchSupplier.Click += new System.EventHandler(this.btnSearchSupplier_Click);
            // 
            // txtSearchSupplier
            // 
            this.txtSearchSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchSupplier.Location = new System.Drawing.Point(17, 38);
            this.txtSearchSupplier.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchSupplier.Name = "txtSearchSupplier";
            this.txtSearchSupplier.Size = new System.Drawing.Size(288, 23);
            this.txtSearchSupplier.TabIndex = 24;
            this.txtSearchSupplier.TextChanged += new System.EventHandler(this.txtSearchSupplier_TextChanged);
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.AllowUserToAddRows = false;
            this.dgvSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuppliers.Location = new System.Drawing.Point(17, 72);
            this.dgvSuppliers.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.RowHeadersWidth = 82;
            this.dgvSuppliers.RowTemplate.Height = 33;
            this.dgvSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuppliers.Size = new System.Drawing.Size(686, 302);
            this.dgvSuppliers.TabIndex = 23;
            this.dgvSuppliers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.supplierDataGridView_CellContentClick);
            // 
            // clientsTab
            // 
            this.clientsTab.Controls.Add(this.btnReactivateClient);
            this.clientsTab.Controls.Add(this.cmbFilterClient);
            this.clientsTab.Controls.Add(this.btnDeactivateClient);
            this.clientsTab.Controls.Add(this.btnEditClient);
            this.clientsTab.Controls.Add(this.btnAddClient);
            this.clientsTab.Controls.Add(this.btnSearchClient);
            this.clientsTab.Controls.Add(this.txtSearchClient);
            this.clientsTab.Controls.Add(this.dgvClients);
            this.clientsTab.Location = new System.Drawing.Point(4, 25);
            this.clientsTab.Margin = new System.Windows.Forms.Padding(2);
            this.clientsTab.Name = "clientsTab";
            this.clientsTab.Padding = new System.Windows.Forms.Padding(2);
            this.clientsTab.Size = new System.Drawing.Size(722, 470);
            this.clientsTab.TabIndex = 2;
            this.clientsTab.Text = "Clients";
            this.clientsTab.UseVisualStyleBackColor = true;
            // 
            // btnReactivateClient
            // 
            this.btnReactivateClient.Location = new System.Drawing.Point(544, 392);
            this.btnReactivateClient.Margin = new System.Windows.Forms.Padding(2);
            this.btnReactivateClient.Name = "btnReactivateClient";
            this.btnReactivateClient.Size = new System.Drawing.Size(129, 32);
            this.btnReactivateClient.TabIndex = 30;
            this.btnReactivateClient.Text = "Reactivate Client";
            this.btnReactivateClient.UseVisualStyleBackColor = true;
            this.btnReactivateClient.Click += new System.EventHandler(this.btnReactivateClient_Click);
            // 
            // cmbFilterClient
            // 
            this.cmbFilterClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterClient.FormattingEnabled = true;
            this.cmbFilterClient.Location = new System.Drawing.Point(611, 41);
            this.cmbFilterClient.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterClient.Name = "cmbFilterClient";
            this.cmbFilterClient.Size = new System.Drawing.Size(96, 21);
            this.cmbFilterClient.TabIndex = 29;
            this.cmbFilterClient.Text = "Filter";
            this.cmbFilterClient.SelectedIndexChanged += new System.EventHandler(this.cmbFilterClient_SelectedIndexChanged);
            // 
            // btnDeactivateClient
            // 
            this.btnDeactivateClient.Location = new System.Drawing.Point(381, 392);
            this.btnDeactivateClient.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeactivateClient.Name = "btnDeactivateClient";
            this.btnDeactivateClient.Size = new System.Drawing.Size(129, 32);
            this.btnDeactivateClient.TabIndex = 28;
            this.btnDeactivateClient.Text = "Deactivate Client";
            this.btnDeactivateClient.UseVisualStyleBackColor = true;
            this.btnDeactivateClient.Click += new System.EventHandler(this.btnDeactivateClient_Click);
            // 
            // btnEditClient
            // 
            this.btnEditClient.Location = new System.Drawing.Point(219, 392);
            this.btnEditClient.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditClient.Name = "btnEditClient";
            this.btnEditClient.Size = new System.Drawing.Size(129, 32);
            this.btnEditClient.TabIndex = 27;
            this.btnEditClient.Text = "Edit Client";
            this.btnEditClient.UseVisualStyleBackColor = true;
            this.btnEditClient.Click += new System.EventHandler(this.editClientBtn_Click);
            // 
            // btnAddClient
            // 
            this.btnAddClient.Location = new System.Drawing.Point(53, 392);
            this.btnAddClient.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(129, 32);
            this.btnAddClient.TabIndex = 26;
            this.btnAddClient.Text = "Add Client";
            this.btnAddClient.UseVisualStyleBackColor = true;
            this.btnAddClient.Click += new System.EventHandler(this.addClientBtn_Click);
            // 
            // btnSearchClient
            // 
            this.btnSearchClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchClient.Location = new System.Drawing.Point(312, 38);
            this.btnSearchClient.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchClient.Name = "btnSearchClient";
            this.btnSearchClient.Size = new System.Drawing.Size(96, 20);
            this.btnSearchClient.TabIndex = 25;
            this.btnSearchClient.Text = "Search";
            this.btnSearchClient.UseVisualStyleBackColor = true;
            this.btnSearchClient.Click += new System.EventHandler(this.btnSearchClient_Click);
            // 
            // txtSearchClient
            // 
            this.txtSearchClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchClient.Location = new System.Drawing.Point(17, 38);
            this.txtSearchClient.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchClient.Name = "txtSearchClient";
            this.txtSearchClient.Size = new System.Drawing.Size(288, 23);
            this.txtSearchClient.TabIndex = 24;
            // 
            // dgvClients
            // 
            this.dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClients.Location = new System.Drawing.Point(17, 72);
            this.dgvClients.Margin = new System.Windows.Forms.Padding(2);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.RowHeadersWidth = 82;
            this.dgvClients.RowTemplate.Height = 33;
            this.dgvClients.Size = new System.Drawing.Size(688, 302);
            this.dgvClients.TabIndex = 23;
            // 
            // purchaseOrdersTab
            // 
            this.purchaseOrdersTab.Controls.Add(this.btnViewPODetails);
            this.purchaseOrdersTab.Controls.Add(this.cmbSetStatusPO);
            this.purchaseOrdersTab.Controls.Add(this.btnSetStatusPO);
            this.purchaseOrdersTab.Controls.Add(this.cmbFilterPO);
            this.purchaseOrdersTab.Controls.Add(this.btnDeletePurchaseOrder);
            this.purchaseOrdersTab.Controls.Add(this.btnEditPurchaseOrder);
            this.purchaseOrdersTab.Controls.Add(this.btnPurchaseOrder);
            this.purchaseOrdersTab.Controls.Add(this.btnSearchPO);
            this.purchaseOrdersTab.Controls.Add(this.txtSearchPO);
            this.purchaseOrdersTab.Controls.Add(this.dgvPurchaseOrders);
            this.purchaseOrdersTab.Location = new System.Drawing.Point(4, 46);
            this.purchaseOrdersTab.Margin = new System.Windows.Forms.Padding(2);
            this.purchaseOrdersTab.Name = "purchaseOrdersTab";
            this.purchaseOrdersTab.Padding = new System.Windows.Forms.Padding(2);
            this.purchaseOrdersTab.Size = new System.Drawing.Size(722, 449);
            this.purchaseOrdersTab.TabIndex = 3;
            this.purchaseOrdersTab.Text = "Purchase Orders";
            this.purchaseOrdersTab.UseVisualStyleBackColor = true;
            // 
            // cmbSetStatusPO
            // 
            this.cmbSetStatusPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSetStatusPO.FormattingEnabled = true;
            this.cmbSetStatusPO.Location = new System.Drawing.Point(496, 41);
            this.cmbSetStatusPO.Margin = new System.Windows.Forms.Padding(2);
            this.cmbSetStatusPO.Name = "cmbSetStatusPO";
            this.cmbSetStatusPO.Size = new System.Drawing.Size(96, 21);
            this.cmbSetStatusPO.TabIndex = 31;
            this.cmbSetStatusPO.Text = "Status";
            // 
            // btnSetStatusPO
            // 
            this.btnSetStatusPO.Location = new System.Drawing.Point(538, 378);
            this.btnSetStatusPO.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetStatusPO.Name = "btnSetStatusPO";
            this.btnSetStatusPO.Size = new System.Drawing.Size(163, 32);
            this.btnSetStatusPO.TabIndex = 30;
            this.btnSetStatusPO.Text = "Set Status";
            this.btnSetStatusPO.UseVisualStyleBackColor = true;
            this.btnSetStatusPO.Click += new System.EventHandler(this.btnSetStatusPO_Click);
            // 
            // cmbFilterPO
            // 
            this.cmbFilterPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterPO.FormattingEnabled = true;
            this.cmbFilterPO.Location = new System.Drawing.Point(607, 41);
            this.cmbFilterPO.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterPO.Name = "cmbFilterPO";
            this.cmbFilterPO.Size = new System.Drawing.Size(96, 21);
            this.cmbFilterPO.TabIndex = 29;
            this.cmbFilterPO.Text = "Filter";
            this.cmbFilterPO.SelectedIndexChanged += new System.EventHandler(this.cmbFilterPO_SelectedIndexChanged);
            // 
            // btnDeletePurchaseOrder
            // 
            this.btnDeletePurchaseOrder.Location = new System.Drawing.Point(356, 378);
            this.btnDeletePurchaseOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeletePurchaseOrder.Name = "btnDeletePurchaseOrder";
            this.btnDeletePurchaseOrder.Size = new System.Drawing.Size(163, 32);
            this.btnDeletePurchaseOrder.TabIndex = 28;
            this.btnDeletePurchaseOrder.Text = "Delete Purchase Order";
            this.btnDeletePurchaseOrder.UseVisualStyleBackColor = true;
            this.btnDeletePurchaseOrder.Click += new System.EventHandler(this.btnDeletePurchaseOrder_Click);
            // 
            // btnEditPurchaseOrder
            // 
            this.btnEditPurchaseOrder.Location = new System.Drawing.Point(186, 378);
            this.btnEditPurchaseOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditPurchaseOrder.Name = "btnEditPurchaseOrder";
            this.btnEditPurchaseOrder.Size = new System.Drawing.Size(150, 32);
            this.btnEditPurchaseOrder.TabIndex = 27;
            this.btnEditPurchaseOrder.Text = "Edit Purchase Order";
            this.btnEditPurchaseOrder.UseVisualStyleBackColor = true;
            this.btnEditPurchaseOrder.Click += new System.EventHandler(this.editPurchaseOrderBtn_Click);
            // 
            // btnPurchaseOrder
            // 
            this.btnPurchaseOrder.Location = new System.Drawing.Point(17, 378);
            this.btnPurchaseOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnPurchaseOrder.Name = "btnPurchaseOrder";
            this.btnPurchaseOrder.Size = new System.Drawing.Size(150, 32);
            this.btnPurchaseOrder.TabIndex = 26;
            this.btnPurchaseOrder.Text = "Add Purchase Order";
            this.btnPurchaseOrder.UseVisualStyleBackColor = true;
            this.btnPurchaseOrder.Click += new System.EventHandler(this.addPurchaseOrderBtn_Click);
            // 
            // btnSearchPO
            // 
            this.btnSearchPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchPO.Location = new System.Drawing.Point(312, 38);
            this.btnSearchPO.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchPO.Name = "btnSearchPO";
            this.btnSearchPO.Size = new System.Drawing.Size(96, 20);
            this.btnSearchPO.TabIndex = 25;
            this.btnSearchPO.Text = "Search";
            this.btnSearchPO.UseVisualStyleBackColor = true;
            this.btnSearchPO.Click += new System.EventHandler(this.btnSearchPO_Click);
            // 
            // txtSearchPO
            // 
            this.txtSearchPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPO.Location = new System.Drawing.Point(17, 38);
            this.txtSearchPO.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchPO.Name = "txtSearchPO";
            this.txtSearchPO.Size = new System.Drawing.Size(288, 23);
            this.txtSearchPO.TabIndex = 24;
            this.txtSearchPO.TextChanged += new System.EventHandler(this.txtSearchPO_TextChanged);
            // 
            // dgvPurchaseOrders
            // 
            this.dgvPurchaseOrders.AllowUserToAddRows = false;
            this.dgvPurchaseOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseOrders.Location = new System.Drawing.Point(17, 72);
            this.dgvPurchaseOrders.Margin = new System.Windows.Forms.Padding(2);
            this.dgvPurchaseOrders.Name = "dgvPurchaseOrders";
            this.dgvPurchaseOrders.ReadOnly = true;
            this.dgvPurchaseOrders.RowHeadersWidth = 82;
            this.dgvPurchaseOrders.RowTemplate.Height = 33;
            this.dgvPurchaseOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPurchaseOrders.Size = new System.Drawing.Size(684, 302);
            this.dgvPurchaseOrders.TabIndex = 23;
            // 
            // salesOrdersTab
            // 
            this.salesOrdersTab.Controls.Add(this.btnShowOrderDetails);
            this.salesOrdersTab.Controls.Add(this.btnSetStatusSO);
            this.salesOrdersTab.Controls.Add(this.cmbSetStatusSO);
            this.salesOrdersTab.Controls.Add(this.cmbFilterOrder);
            this.salesOrdersTab.Controls.Add(this.btnDeleteSalesOrder);
            this.salesOrdersTab.Controls.Add(this.btnEditSalesOrder);
            this.salesOrdersTab.Controls.Add(this.btnAddSalesOrder);
            this.salesOrdersTab.Controls.Add(this.btnSearchOrder);
            this.salesOrdersTab.Controls.Add(this.txtSearchOrder);
            this.salesOrdersTab.Controls.Add(this.dgvOrders);
            this.salesOrdersTab.Location = new System.Drawing.Point(4, 46);
            this.salesOrdersTab.Margin = new System.Windows.Forms.Padding(2);
            this.salesOrdersTab.Name = "salesOrdersTab";
            this.salesOrdersTab.Padding = new System.Windows.Forms.Padding(2);
            this.salesOrdersTab.Size = new System.Drawing.Size(722, 449);
            this.salesOrdersTab.TabIndex = 4;
            this.salesOrdersTab.Text = "Sales Orders";
            this.salesOrdersTab.UseVisualStyleBackColor = true;
            this.salesOrdersTab.Click += new System.EventHandler(this.salesOrdersTab_Click);
            // 
            // btnSetStatusSO
            // 
            this.btnSetStatusSO.Location = new System.Drawing.Point(538, 378);
            this.btnSetStatusSO.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetStatusSO.Name = "btnSetStatusSO";
            this.btnSetStatusSO.Size = new System.Drawing.Size(144, 32);
            this.btnSetStatusSO.TabIndex = 31;
            this.btnSetStatusSO.Text = "Set Status";
            this.btnSetStatusSO.UseVisualStyleBackColor = true;
            this.btnSetStatusSO.Click += new System.EventHandler(this.btnSetStatusSO_Click);
            // 
            // cmbSetStatusSO
            // 
            this.cmbSetStatusSO.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F);
            this.cmbSetStatusSO.FormattingEnabled = true;
            this.cmbSetStatusSO.Location = new System.Drawing.Point(455, 39);
            this.cmbSetStatusSO.Margin = new System.Windows.Forms.Padding(2);
            this.cmbSetStatusSO.Name = "cmbSetStatusSO";
            this.cmbSetStatusSO.Size = new System.Drawing.Size(122, 25);
            this.cmbSetStatusSO.TabIndex = 30;
            this.cmbSetStatusSO.Text = "Status";
            // 
            // cmbFilterOrder
            // 
            this.cmbFilterOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F);
            this.cmbFilterOrder.FormattingEnabled = true;
            this.cmbFilterOrder.Location = new System.Drawing.Point(581, 38);
            this.cmbFilterOrder.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterOrder.Name = "cmbFilterOrder";
            this.cmbFilterOrder.Size = new System.Drawing.Size(122, 25);
            this.cmbFilterOrder.TabIndex = 29;
            this.cmbFilterOrder.Text = "Filter";
            this.cmbFilterOrder.SelectedIndexChanged += new System.EventHandler(this.cmbFilterOrder_SelectedIndexChanged);
            // 
            // btnDeleteSalesOrder
            // 
            this.btnDeleteSalesOrder.Location = new System.Drawing.Point(365, 378);
            this.btnDeleteSalesOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteSalesOrder.Name = "btnDeleteSalesOrder";
            this.btnDeleteSalesOrder.Size = new System.Drawing.Size(144, 32);
            this.btnDeleteSalesOrder.TabIndex = 28;
            this.btnDeleteSalesOrder.Text = "Delete Sales Order";
            this.btnDeleteSalesOrder.UseVisualStyleBackColor = true;
            this.btnDeleteSalesOrder.Click += new System.EventHandler(this.btnDeleteSalesOrder_Click);
            // 
            // btnEditSalesOrder
            // 
            this.btnEditSalesOrder.Location = new System.Drawing.Point(204, 378);
            this.btnEditSalesOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditSalesOrder.Name = "btnEditSalesOrder";
            this.btnEditSalesOrder.Size = new System.Drawing.Size(129, 32);
            this.btnEditSalesOrder.TabIndex = 27;
            this.btnEditSalesOrder.Text = "Edit Sales Order";
            this.btnEditSalesOrder.UseVisualStyleBackColor = true;
            this.btnEditSalesOrder.Click += new System.EventHandler(this.editSalesOrderBtn_Click);
            // 
            // btnAddSalesOrder
            // 
            this.btnAddSalesOrder.Location = new System.Drawing.Point(43, 378);
            this.btnAddSalesOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddSalesOrder.Name = "btnAddSalesOrder";
            this.btnAddSalesOrder.Size = new System.Drawing.Size(129, 32);
            this.btnAddSalesOrder.TabIndex = 26;
            this.btnAddSalesOrder.Text = "Add Sales Order";
            this.btnAddSalesOrder.UseVisualStyleBackColor = true;
            this.btnAddSalesOrder.Click += new System.EventHandler(this.addSalesOrderBtn_Click);
            // 
            // btnSearchOrder
            // 
            this.btnSearchOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchOrder.Location = new System.Drawing.Point(312, 39);
            this.btnSearchOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchOrder.Name = "btnSearchOrder";
            this.btnSearchOrder.Size = new System.Drawing.Size(96, 20);
            this.btnSearchOrder.TabIndex = 25;
            this.btnSearchOrder.Text = "Search";
            this.btnSearchOrder.UseVisualStyleBackColor = true;
            this.btnSearchOrder.Click += new System.EventHandler(this.btnSearchOrder_Click);
            // 
            // txtSearchOrder
            // 
            this.txtSearchOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchOrder.Location = new System.Drawing.Point(17, 38);
            this.txtSearchOrder.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchOrder.Name = "txtSearchOrder";
            this.txtSearchOrder.Size = new System.Drawing.Size(288, 23);
            this.txtSearchOrder.TabIndex = 24;
            this.txtSearchOrder.TextChanged += new System.EventHandler(this.txtSearchOrder_TextChanged);
            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location = new System.Drawing.Point(17, 72);
            this.dgvOrders.Margin = new System.Windows.Forms.Padding(2);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersWidth = 82;
            this.dgvOrders.RowTemplate.Height = 33;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(686, 302);
            this.dgvOrders.TabIndex = 23;
            // 
            // purchaseReturnsTab
            // 
            this.purchaseReturnsTab.Controls.Add(this.btnViewPurchaseReturnDetails);
            this.purchaseReturnsTab.Controls.Add(this.btnAddPurchaseReturn);
            this.purchaseReturnsTab.Controls.Add(this.btnSearchPR);
            this.purchaseReturnsTab.Controls.Add(this.txtSearchPR);
            this.purchaseReturnsTab.Controls.Add(this.dgvPurchaseReturns);
            this.purchaseReturnsTab.Location = new System.Drawing.Point(4, 46);
            this.purchaseReturnsTab.Margin = new System.Windows.Forms.Padding(2);
            this.purchaseReturnsTab.Name = "purchaseReturnsTab";
            this.purchaseReturnsTab.Padding = new System.Windows.Forms.Padding(2);
            this.purchaseReturnsTab.Size = new System.Drawing.Size(722, 449);
            this.purchaseReturnsTab.TabIndex = 6;
            this.purchaseReturnsTab.Text = "Purchase Returns";
            this.purchaseReturnsTab.UseVisualStyleBackColor = true;
            this.purchaseReturnsTab.Click += new System.EventHandler(this.purchaseReturnsTab_Click);
            // 
            // btnAddPurchaseReturn
            // 
            this.btnAddPurchaseReturn.Location = new System.Drawing.Point(158, 393);
            this.btnAddPurchaseReturn.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddPurchaseReturn.Name = "btnAddPurchaseReturn";
            this.btnAddPurchaseReturn.Size = new System.Drawing.Size(213, 32);
            this.btnAddPurchaseReturn.TabIndex = 33;
            this.btnAddPurchaseReturn.Text = "Add Purchase Return";
            this.btnAddPurchaseReturn.UseVisualStyleBackColor = true;
            this.btnAddPurchaseReturn.Click += new System.EventHandler(this.addPurchaseReturnBtn_Click);
            // 
            // btnSearchPR
            // 
            this.btnSearchPR.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchPR.Location = new System.Drawing.Point(312, 38);
            this.btnSearchPR.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchPR.Name = "btnSearchPR";
            this.btnSearchPR.Size = new System.Drawing.Size(96, 20);
            this.btnSearchPR.TabIndex = 32;
            this.btnSearchPR.Text = "Search";
            this.btnSearchPR.UseVisualStyleBackColor = true;
            this.btnSearchPR.Click += new System.EventHandler(this.searchPurchaseReturnBtn_Click);
            // 
            // txtSearchPR
            // 
            this.txtSearchPR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPR.Location = new System.Drawing.Point(17, 38);
            this.txtSearchPR.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchPR.Name = "txtSearchPR";
            this.txtSearchPR.Size = new System.Drawing.Size(288, 23);
            this.txtSearchPR.TabIndex = 31;
            // 
            // dgvPurchaseReturns
            // 
            this.dgvPurchaseReturns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseReturns.Location = new System.Drawing.Point(17, 72);
            this.dgvPurchaseReturns.Margin = new System.Windows.Forms.Padding(2);
            this.dgvPurchaseReturns.Name = "dgvPurchaseReturns";
            this.dgvPurchaseReturns.RowHeadersWidth = 82;
            this.dgvPurchaseReturns.RowTemplate.Height = 33;
            this.dgvPurchaseReturns.Size = new System.Drawing.Size(686, 302);
            this.dgvPurchaseReturns.TabIndex = 30;
            // 
            // salesReturnsTab
            // 
            this.salesReturnsTab.Controls.Add(this.btnSalesReturnDetails);
            this.salesReturnsTab.Controls.Add(this.btnAddSalesReturn);
            this.salesReturnsTab.Controls.Add(this.btnSearchSR);
            this.salesReturnsTab.Controls.Add(this.txtSearchSR);
            this.salesReturnsTab.Controls.Add(this.dgvSalesReturns);
            this.salesReturnsTab.Location = new System.Drawing.Point(4, 46);
            this.salesReturnsTab.Margin = new System.Windows.Forms.Padding(2);
            this.salesReturnsTab.Name = "salesReturnsTab";
            this.salesReturnsTab.Padding = new System.Windows.Forms.Padding(2);
            this.salesReturnsTab.Size = new System.Drawing.Size(722, 449);
            this.salesReturnsTab.TabIndex = 7;
            this.salesReturnsTab.Text = "Sales Returns";
            this.salesReturnsTab.UseVisualStyleBackColor = true;
            this.salesReturnsTab.Click += new System.EventHandler(this.salesReturnsTab_Click);
            // 
            // btnAddSalesReturn
            // 
            this.btnAddSalesReturn.Location = new System.Drawing.Point(164, 393);
            this.btnAddSalesReturn.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddSalesReturn.Name = "btnAddSalesReturn";
            this.btnAddSalesReturn.Size = new System.Drawing.Size(152, 32);
            this.btnAddSalesReturn.TabIndex = 40;
            this.btnAddSalesReturn.Text = "Add Sales Return";
            this.btnAddSalesReturn.UseVisualStyleBackColor = true;
            this.btnAddSalesReturn.Click += new System.EventHandler(this.addSalesReturnBtn_Click);
            // 
            // btnSearchSR
            // 
            this.btnSearchSR.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchSR.Location = new System.Drawing.Point(314, 40);
            this.btnSearchSR.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchSR.Name = "btnSearchSR";
            this.btnSearchSR.Size = new System.Drawing.Size(96, 20);
            this.btnSearchSR.TabIndex = 39;
            this.btnSearchSR.Text = "Search";
            this.btnSearchSR.UseVisualStyleBackColor = true;
            this.btnSearchSR.Click += new System.EventHandler(this.searchSalesReturnBtn_Click);
            // 
            // txtSearchSR
            // 
            this.txtSearchSR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchSR.Location = new System.Drawing.Point(18, 40);
            this.txtSearchSR.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchSR.Name = "txtSearchSR";
            this.txtSearchSR.Size = new System.Drawing.Size(288, 23);
            this.txtSearchSR.TabIndex = 38;
            // 
            // dgvSalesReturns
            // 
            this.dgvSalesReturns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesReturns.Location = new System.Drawing.Point(18, 73);
            this.dgvSalesReturns.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSalesReturns.Name = "dgvSalesReturns";
            this.dgvSalesReturns.RowHeadersWidth = 82;
            this.dgvSalesReturns.RowTemplate.Height = 33;
            this.dgvSalesReturns.Size = new System.Drawing.Size(684, 302);
            this.dgvSalesReturns.TabIndex = 37;
            // 
            // reportsTab
            // 
            this.reportsTab.Controls.Add(this.cmbReport);
            this.reportsTab.Controls.Add(this.dtpTo);
            this.reportsTab.Controls.Add(this.dtpFrom);
            this.reportsTab.Controls.Add(this.label2);
            this.reportsTab.Controls.Add(this.label1);
            this.reportsTab.Controls.Add(this.btnGenerateReport);
            this.reportsTab.Controls.Add(this.dgvReport);
            this.reportsTab.Location = new System.Drawing.Point(4, 25);
            this.reportsTab.Margin = new System.Windows.Forms.Padding(2);
            this.reportsTab.Name = "reportsTab";
            this.reportsTab.Padding = new System.Windows.Forms.Padding(2);
            this.reportsTab.Size = new System.Drawing.Size(722, 470);
            this.reportsTab.TabIndex = 5;
            this.reportsTab.Text = "Reports";
            this.reportsTab.UseVisualStyleBackColor = true;
            // 
            // cmbReport
            // 
            this.cmbReport.FormattingEnabled = true;
            this.cmbReport.Location = new System.Drawing.Point(352, 30);
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.Size = new System.Drawing.Size(353, 24);
            this.cmbReport.TabIndex = 31;
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(89, 45);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(2);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(258, 23);
            this.dtpTo.TabIndex = 30;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(89, 17);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(2);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(258, 23);
            this.dtpFrom.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 48);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 17);
            this.label2.TabIndex = 28;
            this.label2.Text = "Date to";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 17);
            this.label1.TabIndex = 27;
            this.label1.Text = "Date from";
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Location = new System.Drawing.Point(301, 405);
            this.btnGenerateReport.Margin = new System.Windows.Forms.Padding(2);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(129, 32);
            this.btnGenerateReport.TabIndex = 26;
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = true;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(17, 72);
            this.dgvReport.Margin = new System.Windows.Forms.Padding(2);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.RowHeadersWidth = 82;
            this.dgvReport.RowTemplate.Height = 33;
            this.dgvReport.Size = new System.Drawing.Size(688, 302);
            this.dgvReport.TabIndex = 23;
            // 
            // usersTab
            // 
            this.usersTab.Controls.Add(this.btnReactivateUser);
            this.usersTab.Controls.Add(this.cmbFilterUser);
            this.usersTab.Controls.Add(this.btnDeactivateUser);
            this.usersTab.Controls.Add(this.btnEditUser);
            this.usersTab.Controls.Add(this.btnAddUser);
            this.usersTab.Controls.Add(this.btnSearchUser);
            this.usersTab.Controls.Add(this.txtSearchUser);
            this.usersTab.Controls.Add(this.dgvUsers);
            this.usersTab.Location = new System.Drawing.Point(4, 25);
            this.usersTab.Margin = new System.Windows.Forms.Padding(2);
            this.usersTab.Name = "usersTab";
            this.usersTab.Padding = new System.Windows.Forms.Padding(2);
            this.usersTab.Size = new System.Drawing.Size(722, 470);
            this.usersTab.TabIndex = 8;
            this.usersTab.Text = "Users";
            this.usersTab.UseVisualStyleBackColor = true;
            // 
            // btnReactivateUser
            // 
            this.btnReactivateUser.Location = new System.Drawing.Point(554, 398);
            this.btnReactivateUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnReactivateUser.Name = "btnReactivateUser";
            this.btnReactivateUser.Size = new System.Drawing.Size(129, 32);
            this.btnReactivateUser.TabIndex = 30;
            this.btnReactivateUser.Text = "Reactivate User";
            this.btnReactivateUser.UseVisualStyleBackColor = true;
            this.btnReactivateUser.Click += new System.EventHandler(this.btnReactivateUser_Click);
            // 
            // cmbFilterUser
            // 
            this.cmbFilterUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterUser.FormattingEnabled = true;
            this.cmbFilterUser.Location = new System.Drawing.Point(609, 42);
            this.cmbFilterUser.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilterUser.Name = "cmbFilterUser";
            this.cmbFilterUser.Size = new System.Drawing.Size(96, 21);
            this.cmbFilterUser.TabIndex = 29;
            this.cmbFilterUser.Text = "Filter";
            this.cmbFilterUser.SelectedIndexChanged += new System.EventHandler(this.cmbFilterUser_SelectedIndexChanged);
            // 
            // btnDeactivateUser
            // 
            this.btnDeactivateUser.Location = new System.Drawing.Point(388, 398);
            this.btnDeactivateUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeactivateUser.Name = "btnDeactivateUser";
            this.btnDeactivateUser.Size = new System.Drawing.Size(129, 32);
            this.btnDeactivateUser.TabIndex = 28;
            this.btnDeactivateUser.Text = "Deactivate User";
            this.btnDeactivateUser.UseVisualStyleBackColor = true;
            this.btnDeactivateUser.Click += new System.EventHandler(this.btnDeactivateUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Location = new System.Drawing.Point(218, 398);
            this.btnEditUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(129, 32);
            this.btnEditUser.TabIndex = 27;
            this.btnEditUser.Text = "Edit User";
            this.btnEditUser.UseVisualStyleBackColor = true;
            this.btnEditUser.Click += new System.EventHandler(this.editUserBtn_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(44, 398);
            this.btnAddUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(129, 32);
            this.btnAddUser.TabIndex = 26;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.addUserBtn_Click);
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchUser.Location = new System.Drawing.Point(314, 38);
            this.btnSearchUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(96, 20);
            this.btnSearchUser.TabIndex = 25;
            this.btnSearchUser.Text = "Search";
            this.btnSearchUser.UseVisualStyleBackColor = true;
            // 
            // txtSearchUser
            // 
            this.txtSearchUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchUser.Location = new System.Drawing.Point(18, 38);
            this.txtSearchUser.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearchUser.Name = "txtSearchUser";
            this.txtSearchUser.Size = new System.Drawing.Size(288, 23);
            this.txtSearchUser.TabIndex = 24;
            // 
            // dgvUsers
            // 
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(18, 72);
            this.dgvUsers.Margin = new System.Windows.Forms.Padding(2);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersWidth = 82;
            this.dgvUsers.RowTemplate.Height = 33;
            this.dgvUsers.Size = new System.Drawing.Size(685, 302);
            this.dgvUsers.TabIndex = 23;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(511, 44);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(71, 21);
            this.comboBox2.TabIndex = 32;
            // 
            // btnAdjustStock
            // 
            this.btnAdjustStock.Location = new System.Drawing.Point(295, 423);
            this.btnAdjustStock.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdjustStock.Name = "btnAdjustStock";
            this.btnAdjustStock.Size = new System.Drawing.Size(136, 32);
            this.btnAdjustStock.TabIndex = 25;
            this.btnAdjustStock.Text = "Stock Adjustment";
            this.btnAdjustStock.UseVisualStyleBackColor = true;
            this.btnAdjustStock.Click += new System.EventHandler(this.btnAdjustStock_Click);
            // 
            // tabAuditLog
            // 
            this.tabAuditLog.Controls.Add(this.btnRefreshAudit);
            this.tabAuditLog.Controls.Add(this.dgvAuditLog);
            this.tabAuditLog.Location = new System.Drawing.Point(4, 46);
            this.tabAuditLog.Name = "tabAuditLog";
            this.tabAuditLog.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuditLog.Size = new System.Drawing.Size(722, 449);
            this.tabAuditLog.TabIndex = 9;
            this.tabAuditLog.Text = "Audit Log";
            this.tabAuditLog.UseVisualStyleBackColor = true;
            // 
            // dgvAuditLog
            // 
            this.dgvAuditLog.AllowUserToAddRows = false;
            this.dgvAuditLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditLog.Location = new System.Drawing.Point(6, 6);
            this.dgvAuditLog.Name = "dgvAuditLog";
            this.dgvAuditLog.ReadOnly = true;
            this.dgvAuditLog.Size = new System.Drawing.Size(710, 395);
            this.dgvAuditLog.TabIndex = 0;
            this.dgvAuditLog.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnRefreshAudit
            // 
            this.btnRefreshAudit.Location = new System.Drawing.Point(256, 407);
            this.btnRefreshAudit.Name = "btnRefreshAudit";
            this.btnRefreshAudit.Size = new System.Drawing.Size(213, 25);
            this.btnRefreshAudit.TabIndex = 1;
            this.btnRefreshAudit.Text = "Refresh";
            this.btnRefreshAudit.UseVisualStyleBackColor = true;
            this.btnRefreshAudit.Click += new System.EventHandler(this.btnRefreshAudit_Click);
            // 
            // btnViewPODetails
            // 
            this.btnViewPODetails.Location = new System.Drawing.Point(275, 413);
            this.btnViewPODetails.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewPODetails.Name = "btnViewPODetails";
            this.btnViewPODetails.Size = new System.Drawing.Size(150, 32);
            this.btnViewPODetails.TabIndex = 32;
            this.btnViewPODetails.Text = "View Order Details";
            this.btnViewPODetails.UseVisualStyleBackColor = true;
            this.btnViewPODetails.Click += new System.EventHandler(this.btnViewOrderDetails_Click);
            // 
            // btnShowOrderDetails
            // 
            this.btnShowOrderDetails.Location = new System.Drawing.Point(276, 413);
            this.btnShowOrderDetails.Margin = new System.Windows.Forms.Padding(2);
            this.btnShowOrderDetails.Name = "btnShowOrderDetails";
            this.btnShowOrderDetails.Size = new System.Drawing.Size(150, 32);
            this.btnShowOrderDetails.TabIndex = 33;
            this.btnShowOrderDetails.Text = "View Order Details";
            this.btnShowOrderDetails.UseVisualStyleBackColor = true;
            this.btnShowOrderDetails.Click += new System.EventHandler(this.btnShowOrderDetails_Click);
            // 
            // btnViewPurchaseReturnDetails
            // 
            this.btnViewPurchaseReturnDetails.Location = new System.Drawing.Point(393, 393);
            this.btnViewPurchaseReturnDetails.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewPurchaseReturnDetails.Name = "btnViewPurchaseReturnDetails";
            this.btnViewPurchaseReturnDetails.Size = new System.Drawing.Size(150, 32);
            this.btnViewPurchaseReturnDetails.TabIndex = 34;
            this.btnViewPurchaseReturnDetails.Text = "View Order Details";
            this.btnViewPurchaseReturnDetails.UseVisualStyleBackColor = true;
            this.btnViewPurchaseReturnDetails.Click += new System.EventHandler(this.btnViewPurchaseReturnDetails_Click);
            // 
            // btnSalesReturnDetails
            // 
            this.btnSalesReturnDetails.Location = new System.Drawing.Point(401, 393);
            this.btnSalesReturnDetails.Margin = new System.Windows.Forms.Padding(2);
            this.btnSalesReturnDetails.Name = "btnSalesReturnDetails";
            this.btnSalesReturnDetails.Size = new System.Drawing.Size(150, 32);
            this.btnSalesReturnDetails.TabIndex = 41;
            this.btnSalesReturnDetails.Text = "View Order Details";
            this.btnSalesReturnDetails.UseVisualStyleBackColor = true;
            this.btnSalesReturnDetails.Click += new System.EventHandler(this.btnSalesReturnDetails_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 558);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.productsTab.ResumeLayout(false);
            this.productsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.suppliersTab.ResumeLayout(false);
            this.suppliersTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.clientsTab.ResumeLayout(false);
            this.clientsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.purchaseOrdersTab.ResumeLayout(false);
            this.purchaseOrdersTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseOrders)).EndInit();
            this.salesOrdersTab.ResumeLayout(false);
            this.salesOrdersTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.purchaseReturnsTab.ResumeLayout(false);
            this.purchaseReturnsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseReturns)).EndInit();
            this.salesReturnsTab.ResumeLayout(false);
            this.salesReturnsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReturns)).EndInit();
            this.reportsTab.ResumeLayout(false);
            this.reportsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.usersTab.ResumeLayout(false);
            this.usersTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabAuditLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLog)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage productsTab;
        private System.Windows.Forms.TabPage suppliersTab;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Button btnDeactivateProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ComboBox cmbFilterSupplier;
        private System.Windows.Forms.Button btnDeactivateSupplier;
        private System.Windows.Forms.Button btnEditSupplier;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.Button btnSearchSupplier;
        private System.Windows.Forms.TextBox txtSearchSupplier;
        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.TabPage clientsTab;
        private System.Windows.Forms.TabPage salesOrdersTab;
        private System.Windows.Forms.ComboBox cmbFilterClient;
        private System.Windows.Forms.Button btnDeactivateClient;
        private System.Windows.Forms.Button btnEditClient;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnSearchClient;
        private System.Windows.Forms.TextBox txtSearchClient;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.ComboBox cmbFilterOrder;
        private System.Windows.Forms.Button btnDeleteSalesOrder;
        private System.Windows.Forms.Button btnEditSalesOrder;
        private System.Windows.Forms.Button btnAddSalesOrder;
        private System.Windows.Forms.Button btnSearchOrder;
        private System.Windows.Forms.TextBox txtSearchOrder;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.TabPage reportsTab;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.TabPage purchaseReturnsTab;
        private System.Windows.Forms.Button btnAddPurchaseReturn;
        private System.Windows.Forms.Button btnSearchPR;
        private System.Windows.Forms.TextBox txtSearchPR;
        private System.Windows.Forms.DataGridView dgvPurchaseReturns;
        private System.Windows.Forms.TabPage salesReturnsTab;
        private System.Windows.Forms.Button btnAddSalesReturn;
        private System.Windows.Forms.Button btnSearchSR;
        private System.Windows.Forms.TextBox txtSearchSR;
        private System.Windows.Forms.DataGridView dgvSalesReturns;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage usersTab;
        private System.Windows.Forms.ComboBox cmbFilterUser;
        private System.Windows.Forms.Button btnEditUser;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnSearchUser;
        private System.Windows.Forms.TextBox txtSearchUser;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnSetPrice;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Button btnReactivateProduct;
        private System.Windows.Forms.Button btnReactivateSupplier;
        private System.Windows.Forms.Button btnReactivateClient;
        private System.Windows.Forms.Button btnDeactivateUser;
        private System.Windows.Forms.Button btnReactivateUser;
        private System.Windows.Forms.TabPage purchaseOrdersTab;
        private System.Windows.Forms.ComboBox cmbSetStatusPO;
        private System.Windows.Forms.Button btnSetStatusPO;
        private System.Windows.Forms.ComboBox cmbFilterPO;
        private System.Windows.Forms.Button btnDeletePurchaseOrder;
        private System.Windows.Forms.Button btnEditPurchaseOrder;
        private System.Windows.Forms.Button btnPurchaseOrder;
        private System.Windows.Forms.Button btnSearchPO;
        private System.Windows.Forms.TextBox txtSearchPO;
        private System.Windows.Forms.DataGridView dgvPurchaseOrders;
        private System.Windows.Forms.Button btnSetStatusSO;
        private System.Windows.Forms.ComboBox cmbSetStatusSO;
        private System.Windows.Forms.Button btnAdjustStock;
        private System.Windows.Forms.TabPage tabAuditLog;
        private System.Windows.Forms.Button btnRefreshAudit;
        private System.Windows.Forms.DataGridView dgvAuditLog;
        private System.Windows.Forms.Button btnViewPODetails;
        private System.Windows.Forms.Button btnShowOrderDetails;
        private System.Windows.Forms.Button btnViewPurchaseReturnDetails;
        private System.Windows.Forms.Button btnSalesReturnDetails;
    }
}