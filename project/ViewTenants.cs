using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adv_DBMS_Proj1
{
    public partial class ViewTenants : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public ViewTenants()
        {
            InitializeComponent();
            this.Load += new EventHandler(ViewTenants_Load);
        }

        private void ViewTenants_Load(object sender, EventArgs e)
        {
            LoadTenants();
        }

        private void LoadTenants()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("GetTenants", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ViewTenantsdataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ViewPropertiesdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
