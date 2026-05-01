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
    public partial class DeleteTenant : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public DeleteTenant()
        {
            InitializeComponent();
            this.Load += new EventHandler(DeleteTenant_Load);
        }

        private void LoadTenants()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("GetTenants", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                tenantidcomboBox.Items.Clear();

                while (dr.Read())
                {
                    tenantidcomboBox.Items.Add(dr["TenantID"].ToString());
                }

                dr.Close();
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

        private void DeleteTenant_Load(object sender, EventArgs e)
        {
            LoadTenants();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deletetenantbutton_Click(object sender, EventArgs e)
        {
            if (tenantidcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a Tenant ID first!");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this tenant?",
                "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("DeleteTenant", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenantID", Convert.ToInt32(tenantidcomboBox.SelectedItem));

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Tenant deleted successfully!");

                    LoadTenants();
                }
                else
                {
                    MessageBox.Show("No record found to delete!");
                }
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

        private void DeleteTenant_Load_1(object sender, EventArgs e)
        {

        }
    }
}
