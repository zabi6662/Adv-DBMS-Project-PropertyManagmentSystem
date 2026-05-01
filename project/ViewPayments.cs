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
    public partial class ViewPayments : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public ViewPayments()
        {
            InitializeComponent();
            this.Load += ViewPayments_Load;
        }

        private void ViewPayments_Load(object sender, EventArgs e)
        {
            LoadPayments();
        }

        private void LoadPayments()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand("GetPayments", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ViewPaymentsdataGridView.DataSource = dt;

                ViewPaymentsdataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ViewPaymentsdataGridView.ReadOnly = true;
                ViewPaymentsdataGridView.AllowUserToAddRows = false;
                ViewPaymentsdataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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

        private void projecttitle_Click(object sender, EventArgs e)
        {
        }

        private void ViewAgreementsdataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
