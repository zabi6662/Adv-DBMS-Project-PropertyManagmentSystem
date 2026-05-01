using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Windows.Forms;

namespace Adv_DBMS_Proj1
{
    public partial class ViewAgreements : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public ViewAgreements()
        {
            InitializeComponent();
            this.Load += new EventHandler(ViewAgreements_Load);
        }

        
        private void ViewAgreements_Load(object sender, EventArgs e)
        {
            LoadAgreements();
        }

        
        private void LoadAgreements()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand("GetAgreements", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ViewAgreementsdataGridView.DataSource = dt;

                
                ViewAgreementsdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ViewAgreementsdataGridView.ReadOnly = true;
                ViewAgreementsdataGridView.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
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
    }
}