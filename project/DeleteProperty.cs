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
    public partial class DeleteProperty : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public DeleteProperty()
        {
            InitializeComponent();
            this.Load += new EventHandler(DeleteProperty_Load);
        }

        private void LoadProperties()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("GetProperties", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                propertyidcomboBox.Items.Clear();

                while (dr.Read())
                {
                    propertyidcomboBox.Items.Add(dr["PropertyID"].ToString());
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

        private void DeleteProperty_Load(object sender, EventArgs e)
        {
            LoadProperties();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        

        private void deletepropertybutton_Click_1(object sender, EventArgs e)
        {

            if (propertyidcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a Property ID first!");
                return;
            }

            
            if (MessageBox.Show("Are you sure you want to delete this property?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("DeleteProperty", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PropertyID", Convert.ToInt32(propertyidcomboBox.SelectedItem));

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Property deleted successfully!");

                    LoadProperties();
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
    }
}