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
    public partial class EditProperty : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        int selectedOwnerID; 

        public EditProperty()
        {
            InitializeComponent();
            this.Load += new EventHandler(EditProperty_Load);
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

        private void EditProperty_Load(object sender, EventArgs e)
        {
            LoadProperties();
        }

        
        private void propertyidcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPropertyData();
        }

        private void LoadPropertyData()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Properties WHERE PropertyID = @PropertyID", con);
                cmd.Parameters.AddWithValue("@PropertyID", Convert.ToInt32(propertyidcomboBox.SelectedItem));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    selectedOwnerID = Convert.ToInt32(dr["OwnerID"]); 

                    propertytitletextBox.Text = dr["Title"].ToString();
                    propertylocationtextBox.Text = dr["Location"].ToString();
                    propertycitytextBox.Text = dr["City"].ToString();
                    propertybedroomstextBox.Text = dr["Bedrooms"].ToString();
                    propertyrenttextBox.Text = dr["RentAmount"].ToString();
                    propertystatustextBox.Text = dr["Status"].ToString();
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

        private void editpropertybutton_Click(object sender, EventArgs e)
        {
            if (propertyidcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select Property ID!");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("UpdateProperty", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PropertyID", Convert.ToInt32(propertyidcomboBox.SelectedItem));
                cmd.Parameters.AddWithValue("@OwnerID", selectedOwnerID); 
                cmd.Parameters.AddWithValue("@Title", propertytitletextBox.Text);
                cmd.Parameters.AddWithValue("@Location", propertylocationtextBox.Text);
                cmd.Parameters.AddWithValue("@City", propertycitytextBox.Text);
                cmd.Parameters.AddWithValue("@Bedrooms", Convert.ToInt32(propertybedroomstextBox.Text));
                cmd.Parameters.AddWithValue("@RentAmount", Convert.ToDecimal(propertyrenttextBox.Text));
                cmd.Parameters.AddWithValue("@Status", propertystatustextBox.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Property updated successfully!");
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

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}