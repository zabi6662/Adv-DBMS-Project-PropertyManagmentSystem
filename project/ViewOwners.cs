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
    public partial class ViewOwners : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public ViewOwners()
        {
            InitializeComponent();
            this.Load += new EventHandler(ViewOwners_Load); 
        }

        private void ViewOwners_Load(object sender, EventArgs e)
        {
            LoadOwners();
        }

        private void LoadOwners()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("GetOwners", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ViewOwnersdataGridView.DataSource = dt;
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

        private void ViewAgreementsdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void projecttitle_Click(object sender, EventArgs e)
        {
        }
    }
}
