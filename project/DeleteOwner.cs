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
    public partial class DeleteOwner : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public DeleteOwner()
        {
            InitializeComponent();
            this.Load += new EventHandler(DeleteOwner_Load);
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
        private void DeleteOwner_Load(object sender, EventArgs e)
        {
            LoadOwners();
        }

        private void propertyidlabel_Click(object sender, EventArgs e)
        {

        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deleteownerbutton_Click(object sender, EventArgs e)
        {
            if (owneridcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an Owner ID first!");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("DeleteOwner", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OwnerID", Convert.ToInt32(owneridcomboBox.SelectedItem));

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Owner deleted successfully!");

                    LoadOwners();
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
