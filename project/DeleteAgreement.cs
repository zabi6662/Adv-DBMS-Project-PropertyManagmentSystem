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
    public partial class DeleteAgreement : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public DeleteAgreement()
        {
            InitializeComponent();
            this.Load += new EventHandler(DeleteAgreement_Load);
        }

        private void LoadAgreements()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("GetAgreements", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                agreementidcomboBox.Items.Clear();

                while (dr.Read())
                {
                    agreementidcomboBox.Items.Add(dr["AgreementID"].ToString());
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading agreements: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            agreementidcomboBox.SelectedIndex = -1;
        }

        private void DeleteAgreement_Load(object sender, EventArgs e)
        {
            LoadAgreements();
        }

        private void deleteagreementbutton_Click(object sender, EventArgs e)
        {
            if (agreementidcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select an Agreement ID first!");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("DeleteAgreement", con);
                cmd.CommandType = CommandType.StoredProcedure;

                int id = Convert.ToInt32(agreementidcomboBox.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@AgreementID", id);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Agreement deleted successfully!");
                    LoadAgreements();
                }
                else
                {
                    MessageBox.Show("No record found to delete!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting agreement: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        

        private void backbutton_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
