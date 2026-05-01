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
    public partial class DeletePayment : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public DeletePayment()
        {
            InitializeComponent();
            this.Load += new EventHandler(DeletePayment_Load);
        }

        private void LoadPayments()
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("GetPayments", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                paymentidcomboBox.Items.Clear();

                while (dr.Read())
                {
                    paymentidcomboBox.Items.Add(dr["PaymentID"].ToString());
                }

                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            paymentidcomboBox.SelectedIndex = -1;
        }

        private void DeletePayment_Load(object sender, EventArgs e)
        {
            LoadPayments();
        }

        private void deletepaymentbutton_Click(object sender, EventArgs e)
        {
            if (paymentidcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a Payment ID first!");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("DeletePayment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                int id = Convert.ToInt32(paymentidcomboBox.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@PaymentID", id);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Payment deleted successfully!");
                    LoadPayments();
                }
                else
                {
                    MessageBox.Show("No record found to delete!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting payment: " + ex.Message);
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
