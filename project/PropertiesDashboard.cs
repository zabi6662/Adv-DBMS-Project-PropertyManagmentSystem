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
    public partial class PropertiesDashbard : Form
    {
        SqlConnection con = DatabaseHelper.GetConnection();
        public PropertiesDashbard()
        {
            InitializeComponent();
        }

        private void logoutbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void viewpropertybutton_Click(object sender, EventArgs e)
        {
            ViewProperties f = new ViewProperties();
            f.ShowDialog();
        }

        private void addpropertiesbutton_Click(object sender, EventArgs e)
        {
            AddProperty f = new AddProperty();
            f.ShowDialog();
        }

        private void editpropertiesbutton_Click(object sender, EventArgs e)
        {
            EditProperty f = new EditProperty();
            f.ShowDialog();
        }

        private void deletepropertiesbutton_Click(object sender, EventArgs e)
        {
            DeleteProperty f = new DeleteProperty();
            f.ShowDialog();
        }
    }
}
