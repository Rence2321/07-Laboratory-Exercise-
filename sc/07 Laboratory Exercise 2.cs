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
using System.Drawing.Text;

namespace DBSample
{
    public partial class Form1 : Form
    {
        string connectionString = "Server =. \\SQLEXPRESS ; Initital Catalog =  ; Trusted_Connection=true;";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                lblRecords.Items.Clear();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM lblRecords",conn))
                {
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ListViewItem item = new ListViewItem(dr.GetInt32(0).ToString());
                        item.SubItems.Add(dr.GetString(1));
                        item.SubItems.Add(dr.GetString(2));
                        item.SubItems.Add(dr.GetInt32(3).ToString());
                        item.SubItems.Add(dr.GetString(4));
                        lblRecords.Items.Add(item);

                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                lblRecords.Items.Clear();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO lblRecords ( FirstName , LastName ) VALUES ('"+txtFirstName.Text+"', '"+txtLastName.Text+"')", conn))
                {
                   cmd.ExecuteNonQuery();
                    MessageBox.Show("Records are being shown");

                    
                }
            }
        }
    }
}
