using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Windows.Forms;

namespace Adv_DBMS_Proj1
{
    public partial class RentalAgreementDashboard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();

        public RentalAgreementDashboard()
        {
            InitializeComponent();

            this.Load += new EventHandler(RentalAgreementDashboard_Load);
            selectpropertycomboBox.SelectedIndexChanged += selectpropertycomboBox_SelectedIndexChanged;
        }

        private void RentalAgreementDashboard_Load(object sender, EventArgs e)
        {
            LoadProperties();
            LoadTenants();
        }

        private void LoadProperties()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("GetProperties", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);

                selectpropertycomboBox.DataSource = dt;
                selectpropertycomboBox.DisplayMember = "Title";
                selectpropertycomboBox.ValueMember = "PropertyID";

                selectpropertycomboBox.SelectedIndex = -1;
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

        private void LoadTenants()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter("GetTenants", con);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);

                selecttenantcomboBox.DataSource = dt;
                selecttenantcomboBox.DisplayMember = "Name";
                selecttenantcomboBox.ValueMember = "TenantID";

                selecttenantcomboBox.SelectedIndex = -1;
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

        private void selectpropertycomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectpropertycomboBox.SelectedValue == null)
                return;

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT dbo.GetPropertyRent(@id)", con);

                cmd.Parameters.AddWithValue("@id", selectpropertycomboBox.SelectedValue);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    renttextBox.Text = result.ToString();
                }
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

        private void createagreementbutton_Click(object sender, EventArgs e)
        {
            if (selectpropertycomboBox.SelectedValue == null ||
                selecttenantcomboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select Property and Tenant!");
                return;
            }

            if (renttextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Rent Amount!");
                return;
            }

            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                MessageBox.Show("End Date must be greater than Start Date!");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand("CreateAgreement", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PropertyID", selectpropertycomboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@TenantID", selecttenantcomboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@StartDate", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@EndDate", dateTimePicker2.Value);
                cmd.Parameters.AddWithValue("@RentAmount", Convert.ToDecimal(renttextBox.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Agreement Created Successfully!");

                selectpropertycomboBox.SelectedIndex = -1;
                selecttenantcomboBox.SelectedIndex = -1;
                renttextBox.Text = "";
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

        private void viewageementsbutton_Click(object sender, EventArgs e)
        {
            ViewAgreements f = new ViewAgreements();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DeleteAgreement f = new DeleteAgreement();
            f.ShowDialog();
        }
    }
}