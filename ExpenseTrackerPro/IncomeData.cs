using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTrackerPro
{
    internal class IncomeData
    {
        public int ID { get; set; }
        public string Categeory { get; set; }
        public string Amount { get; set; }
        public string Description { get; set; }
        public string DateIncome {  get; set; }
        public List<IncomeData> incomeListData()
        {
            List<IncomeData> listData = new List<IncomeData>();
            SqlConnection con = new DBConnection().openConnection();
            string selectData = "SELECT * FROM income";
            using (SqlCommand cmd = new SqlCommand(selectData, con))
            {
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    IncomeData iData = new IncomeData();
                    iData.ID = (int)reader["id"];
                    iData.Categeory = reader["category"].ToString();
                    iData.Amount = reader["amount"].ToString();
                    iData.Description = reader["description"].ToString();
                    iData.DateIncome = ((DateTime)reader["date_income"]).ToString("MM-dd-yyyy");
                    listData.Add(iData);
                }
            }
            return listData;
        }
    }
}
