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
    public partial class AddTenant : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public AddTenant()
        {
            InitializeComponent();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addtenantbutton_Click(object sender, EventArgs e)
        {
            if (tenantnametextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Tenant Name!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("AddTenant", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", tenantnametextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", tenantphonetextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@CNIC", tenantcnictextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", tenantemailtextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Occupation", tenantoccupationtextBox.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Tenant added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                tenantnametextBox.Text = "";
                tenantphonetextBox.Text = "";
                tenantcnictextBox.Text = "";
                tenantemailtextBox.Text = "";
                tenantoccupationtextBox.Text = "";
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
    }
}
