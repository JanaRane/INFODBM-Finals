using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace INFODBM_Finals
{
    public partial class EditClient : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public int ContactId { get; set; }
        public EditClient()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditClient_Load(object sender, EventArgs e)
        {

        }
    }
}
