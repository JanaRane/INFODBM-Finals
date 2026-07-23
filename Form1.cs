using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void addProductBtn_Click(object sender, EventArgs e)
        {
            AddProduct addProductForm = new AddProduct();
            addProductForm.ShowDialog();
        }

        private void editProductBtn_Click(object sender, EventArgs e)
        {
            EditProduct editProductForm = new EditProduct();
            editProductForm.ShowDialog();
        }

        private void addSupplierBtn_Click(object sender, EventArgs e)
        {
            AddSupplier addSupplierForm = new AddSupplier();
            addSupplierForm.ShowDialog();
        }

        private void editSupplierBtn_Click(object sender, EventArgs e)
        {
            EditSupplier editSupplierForm = new EditSupplier();
            editSupplierForm.ShowDialog();
        }

        private void addClientBtn_Click(object sender, EventArgs e)
        {
            AddClient addClientForm = new AddClient();
            addClientForm.ShowDialog();
        }

        private void editClientBtn_Click(object sender, EventArgs e)
        {
            EditClient editClientForm = new EditClient();
            editClientForm.ShowDialog();
        }

        private void addPurchaseOrderBtn_Click(object sender, EventArgs e)
        {
            AddPurchaseOrder addPurchaseOrderForm = new AddPurchaseOrder();
            addPurchaseOrderForm.ShowDialog();
        }

        private void editPurchaseOrderBtn_Click(object sender, EventArgs e)
        {
            EditPurchaseOrder editPurchaseOrderForm = new EditPurchaseOrder();
            editPurchaseOrderForm.ShowDialog();
        }

        private void addSalesOrderBtn_Click(object sender, EventArgs e)
        {
            AddSalesOrder addSalesOrderForm = new AddSalesOrder();
            addSalesOrderForm.ShowDialog();
        }

        private void editSalesOrderBtn_Click(object sender, EventArgs e)
        {
            EditSalesOrder editSalesOrderForm = new EditSalesOrder();
            editSalesOrderForm.ShowDialog();
        }

        private void addPurchaseReturnBtn_Click(object sender, EventArgs e)
        {
            AddPurchaseReturns addPurchaseReturnForm = new AddPurchaseReturns();
            addPurchaseReturnForm.ShowDialog();
        }

        private void editPurchaseReturnBtn_Click(object sender, EventArgs e)
        {
            EditPurchaseReturn editPurchaseReturnForm = new EditPurchaseReturn();
            editPurchaseReturnForm.ShowDialog();
        }

        private void addSalesReturnBtn_Click(object sender, EventArgs e)
        {
            AddSalesReturn addSalesReturnForm = new AddSalesReturn();
            addSalesReturnForm.ShowDialog();
        }

        private void editSalesReturnBtn_Click(object sender, EventArgs e)
        {
            EditSalesReturn editSalesReturnForm = new EditSalesReturn();
            editSalesReturnForm.ShowDialog();
        }

        private void setProductPriceBtn_Click(object sender, EventArgs e)
        {
            SetProductPrice setProductPriceForm = new SetProductPrice();
            setProductPriceForm.ShowDialog();
        }

        private void addUserBtn_Click(object sender, EventArgs e)
        {
            AddUser addUserForm = new AddUser();
            addUserForm.ShowDialog();
        }

        private void editUserBtn_Click(object sender, EventArgs e)
        {
            EditUser editUserForm = new EditUser();
            editUserForm.ShowDialog();
        }
    }
}
