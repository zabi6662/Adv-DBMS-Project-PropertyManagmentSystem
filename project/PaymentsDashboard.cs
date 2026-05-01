using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Windows.Forms;

namespace Adv_DBMS_Proj1
{
    public partial class PaymentsDashboard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public PaymentsDashboard()
        {
            InitializeComponent();
            this.Load += PaymentsDashboard_Load;
        }

        private void PaymentsDashboard_Load(object sender, EventArgs e)
        {
            LoadAgreements();
        }

        private void LoadAgreements()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("GetAgreements", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);

                selectagreementcomboBox.DataSource = dt;
                selectagreementcomboBox.DisplayMember = "AgreementID";
                selectagreementcomboBox.ValueMember = "AgreementID";

                selectagreementcomboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void viewpaymentsbutton_Click(object sender, EventArgs e)
        {
            ViewPayments f = new ViewPayments();
            f.ShowDialog();
        }

        private void makepaymentbutton_Click(object sender, EventArgs e)
        {
            if (selectagreementcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Agreement!");
                return;
            }

            if (amountpaidtextBox.Text.Trim() == "")
            {
                MessageBox.Show("Enter Amount!");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(amountpaidtextBox.Text, out amount))
            {
                MessageBox.Show("Invalid amount!");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand("AddPayment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AgreementID", selectagreementcomboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@PaymentDate", paymentdateTimePicker.Value);
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentmethodcomboBox.Text);

                cmd.Parameters.AddWithValue("@Status", "Pending");

                cmd.ExecuteNonQuery();

                MessageBox.Show("Payment Added Successfully!");

                selectagreementcomboBox.SelectedIndex = -1;
                amountpaidtextBox.Clear();
                paymentmethodcomboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

        private void deletepaymentbutton_Click(object sender, EventArgs e)
        {
            DeletePayment f = new DeletePayment();
            f.ShowDialog();
        }
    }
}