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
    public partial class TenantDshboard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public TenantDshboard()
        {
            InitializeComponent();
        }

        private void addtenantbutton_Click(object sender, EventArgs e)
        {
            AddTenant f = new AddTenant();
            f.ShowDialog();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewtenantbutton_Click(object sender, EventArgs e)
        {
            ViewTenants f = new ViewTenants();
            f.ShowDialog();
        }

        private void edittenantbutton_Click(object sender, EventArgs e)
        {
            EditTenant f = new EditTenant();
            f.ShowDialog();
        }

        private void deletetenantbutton_Click(object sender, EventArgs e)
        {
            DeleteTenant f = new DeleteTenant();
            f.ShowDialog();
        }
    }
}
