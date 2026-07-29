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
    public partial class ReturnDetailsView : Form
    {
        private static readonly string ConnString = ConfigurationManager.ConnectionStrings["InventoryDb"].ConnectionString;

        public int ReturnId { get; set; }

        public ReturnDetailsView()
        {
            InitializeComponent();
            Load += (s, e) => LoadDetails();
        }
        private void LoadDetails()
        {
            this.Text = "Return #" + ReturnId + " — Details";

            using (var conn = new SqlConnection(ConnString))
            using (var cmd = new SqlCommand("SELECT * FROM dbo.fn_ReturnLines(@rid)", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@rid", SqlDbType.Int).Value = ReturnId;
                var t = new DataTable();
                adapter.Fill(t);
                dgvDetails.DataSource = t;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
