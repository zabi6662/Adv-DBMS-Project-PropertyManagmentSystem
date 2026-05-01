using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adv_DBMS_Proj1
{
    public partial class AddOwner : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public AddOwner()
        {
            InitializeComponent();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addownerbutton_Click(object sender, EventArgs e)
        {
            
            if (ownernametextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Owner Name!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AddOwner", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", ownernametextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", ownerphonetextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@CNIC", ownercnictextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", owneremailtextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", owneraddresstextBox.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Owner added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                
                ownernametextBox.Text = "";
                ownerphonetextBox.Text = "";
                ownercnictextBox.Text = "";
                owneremailtextBox.Text = "";
                owneraddresstextBox.Text = "";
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
