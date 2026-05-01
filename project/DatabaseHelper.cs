using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Adv_DBMS_Proj1
{
    internal class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}
