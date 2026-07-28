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
    public partial class EditPurchaseReturn : Form
    {
        public EditPurchaseReturn()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void supplierTxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
