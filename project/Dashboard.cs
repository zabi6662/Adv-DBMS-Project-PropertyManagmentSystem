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
    public partial class Dashboard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public Dashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void logoutbutton_Click(object sender, EventArgs e)
        {
            LoginPage login = new LoginPage(); 
            login.ShowDialog();             

            this.Close();              
        }

        private void manageownerbutton_Click(object sender, EventArgs e)
        {
            OwnerDashboard f = new OwnerDashboard();
            f.ShowDialog();
        }

        private void managepropertiesbutton_Click(object sender, EventArgs e)
        {
            PropertiesDashbard f = new PropertiesDashbard();
            f.ShowDialog();
        }

        private void managetenantbutton_Click(object sender, EventArgs e)
        {
            TenantDshboard f = new TenantDshboard();
            f.ShowDialog();
        }

        private void reportsbutton_Click(object sender, EventArgs e)
        {
            ReportsDashboard f = new ReportsDashboard();
            f.ShowDialog();
        }

        private void manageagreementbutton_Click(object sender, EventArgs e)
        {
            RentalAgreementDashboard f = new RentalAgreementDashboard();
            f.ShowDialog();
        }

        private void managepaymentbutton_Click(object sender, EventArgs e)
        {
            PaymentsDashboard f = new PaymentsDashboard();
            f.ShowDialog();
        }
    }
}
