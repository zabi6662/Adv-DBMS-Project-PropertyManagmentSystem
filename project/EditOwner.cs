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
    public partial class EditOwner : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public EditOwner()
        {
            InitializeComponent();
            this.Load += new EventHandler(EditOwner_Load); 
        }
        private void LoadOwners()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("GetOwners", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                owneridcomboBox.Items.Clear();

                while (dr.Read())
                {
                    owneridcomboBox.Items.Add(dr["OwnerID"].ToString());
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

        private void EditOwner_Load(object sender, EventArgs e)
        {
            LoadOwners();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editownerbutton_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("UpdateOwner", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OwnerID", Convert.ToInt32(owneridcomboBox.SelectedItem));

                cmd.Parameters.AddWithValue("@Name", ownernametextBox.Text);
                cmd.Parameters.AddWithValue("@Phone", ownerphonetextBox.Text);
                cmd.Parameters.AddWithValue("@CNIC", ownercnictextBox.Text);
                cmd.Parameters.AddWithValue("@Email", owneremailtextBox.Text);
                cmd.Parameters.AddWithValue("@Address", owneraddresstextBox.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Owner updated successfully!");
                }
                else
                {
                    MessageBox.Show("No record updated. Check Owner ID!");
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
