using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTrackerPro
{
    internal class ExpensesData
    {
        public int ID { get; set; }
        public string Categeory { get; set; }
        public string Cost { get; set; }
        public string Description { get; set; }
        public string DateExpense { get; set; }
        public List<ExpensesData> expensesListData()
        {
            List<ExpensesData> listData = new List<ExpensesData>();
            SqlConnection con = new DBConnection().openConnection();
            string selectData = "SELECT * FROM expenses";
            using (SqlCommand cmd = new SqlCommand(selectData, con))
            {
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ExpensesData eData = new ExpensesData();
                    eData.ID = (int)reader["id"];
                    eData.Categeory = reader["category"].ToString();
                    eData.Cost = reader["cost"].ToString();
                    eData.Description = reader["description"].ToString();
                    eData.DateExpense = ((DateTime)reader["date_expense"]).ToString("MM-dd-yyyy");
                    listData.Add(eData);
                }
            }
            return listData;
        }
    }
}
