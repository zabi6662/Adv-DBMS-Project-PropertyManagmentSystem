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
    public partial class AddProperty : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public AddProperty()
        {
            InitializeComponent();
            this.Load += new EventHandler(AddProperty_Load);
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

        private void AddProperty_Load(object sender, EventArgs e)
        {
            LoadOwners();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addpropertybutton_Click(object sender, EventArgs e)
        {
            
            if (propertytitletextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Property Title!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (owneridcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select Owner ID!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("AddProperty", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OwnerID", Convert.ToInt32(owneridcomboBox.SelectedItem));
                cmd.Parameters.AddWithValue("@Title", propertytitletextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Location", propertylocationtextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@City", propertycitytextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Bedrooms", Convert.ToInt32(propertybedroomstextBox.Text));
                cmd.Parameters.AddWithValue("@RentAmount", Convert.ToDecimal(propertyrenttextBox.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Property added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                
                owneridcomboBox.SelectedIndex = -1;
                propertytitletextBox.Text = "";
                propertylocationtextBox.Text = "";
                propertycitytextBox.Text = "";
                propertybedroomstextBox.Text = "";
                propertyrenttextBox.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}
