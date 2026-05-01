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
    public partial class EditTenant : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public EditTenant()
        {
            InitializeComponent();
            this.Load += new EventHandler(EditTenant_Load);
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

        private void EditTenant_Load(object sender, EventArgs e)
        {
            LoadTenants();
        }



        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void edittenantbutton_Click(object sender, EventArgs e)
        {
            if (tenantidcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a Tenant ID!");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("UpdateTenant", con);
                cmd.CommandType = CommandType.StoredProcedure;

                
                cmd.Parameters.AddWithValue("@TenantID", Convert.ToInt32(tenantidcomboBox.SelectedItem));

                
                cmd.Parameters.AddWithValue("@Name", tenantnametextBox.Text);
                cmd.Parameters.AddWithValue("@Phone", tenantphonetextBox.Text);
                cmd.Parameters.AddWithValue("@CNIC", tenantcnictextBox.Text);
                cmd.Parameters.AddWithValue("@Email", tenantemailtextBox.Text);
                cmd.Parameters.AddWithValue("@Occupation", tenantoccupationtextBox.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Tenant updated successfully!");
                }
                else
                {
                    MessageBox.Show("No record updated!");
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
    }
}
