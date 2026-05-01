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
    public partial class OwnerDashboard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public OwnerDashboard()
        {
            InitializeComponent();
        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewownerbutton_Click(object sender, EventArgs e)
        {
            ViewOwners f = new ViewOwners();
            f.ShowDialog();
        }

        private void addownerbutton_Click(object sender, EventArgs e)
        {
            AddOwner f = new AddOwner();
            f.ShowDialog();
        }

        private void editownerbutton_Click(object sender, EventArgs e)
        {
            EditOwner f = new EditOwner();
            f.ShowDialog();
        }

        private void deleteownerbutton_Click(object sender, EventArgs e)
        {
            DeleteOwner f = new DeleteOwner();
            f.ShowDialog();
        }
    }
}
