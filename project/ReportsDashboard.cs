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
    public partial class ReportsDashboard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public ReportsDashboard()
        {
            InitializeComponent();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewpropertiesbutton_Click(object sender, EventArgs e)
        {
            ViewProperties f = new ViewProperties();
            f.ShowDialog();
        }

        private void viewtenantsbutton_Click(object sender, EventArgs e)
        {
            ViewTenants f = new ViewTenants();
            f.ShowDialog();
        }

        private void viewownersbutton_Click(object sender, EventArgs e)
        {
            ViewOwners f = new ViewOwners();
            f.ShowDialog();
        }

        private void viewpaymentsbutton_Click(object sender, EventArgs e)
        {
            ViewPayments f = new ViewPayments();
            f.ShowDialog();
        }

        private void viewagreementsbutton_Click(object sender, EventArgs e)
        {
            ViewAgreements f = new ViewAgreements();
            f.ShowDialog();
        }
    }
}
