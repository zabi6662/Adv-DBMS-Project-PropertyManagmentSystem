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
    public partial class SignUpPage : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public SignUpPage()
        {
            InitializeComponent();
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            LoginPage f = new LoginPage();
            f.ShowDialog();
        }

        private void signupbutton_Click(object sender, EventArgs e)
        {
            
            if (usernametextBox.Text.Trim() == "" || passwordtextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please fill in both Username and Password!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AddUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", usernametextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", passwordtextBox.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account created successfully! You can now login.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                con.Close();
                this.Close();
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
