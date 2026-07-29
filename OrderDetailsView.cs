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
    public partial class OrderDetailsView : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;
        public int OrderId { get; set; }
        public OrderDetailsView()
        {
            InitializeComponent();
            Load += (s, e) => LoadDetails();
        }
        private void LoadDetails()
        {
            this.Text = "Order #" + OrderId + " — Details";

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.fn_OrderLines(@oid)", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@oid", SqlDbType.Int).Value = OrderId;
                var t = new DataTable();
                adapter.Fill(t);
                dgvDetails.DataSource = t;
            }
        }
        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
