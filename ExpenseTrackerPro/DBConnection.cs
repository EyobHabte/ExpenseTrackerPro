using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerPro
{
    internal class DBConnection
    {
        string connectionString;
        SqlConnection connection;
        public DBConnection()
        {
        }
        public SqlConnection openConnection()
        {
            try
            {
                connectionString = "Data Source=MACC1D4\\SQLEXPRESS;Initial Catalog=expense;Integrated Security=True;Encrypt=False";
                connection = new SqlConnection(connectionString);
                connection.Open();
            }
            catch (Exception dbEx) { if (MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK) { Environment.Exit(0); } }
            return connection;
        }
        public void closeConnection() { connection.Close(); }
    }
}
