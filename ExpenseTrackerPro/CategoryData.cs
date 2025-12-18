using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTrackerPro
{
    internal class CategoryData
    {
        public int ID { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string Date { get; set; }
        public List<CategoryData> categoryListData()
        {
            List<CategoryData> listData=new List<CategoryData> ();
            SqlConnection con = new DBConnection().openConnection();
            string selectData = "SELECT * FROM categories";
            using(SqlCommand cmd = new SqlCommand(selectData,con)) 
            {
                SqlDataReader reader= cmd.ExecuteReader();
                while (reader.Read())
                {
                    CategoryData cData=new CategoryData ();
                    cData.ID = (int)reader["id"];
                    cData.Category = reader["category"].ToString();
                    cData.Type = reader["type"].ToString();
                    cData.Status = reader["status"].ToString();
                    cData.Date = ((DateTime)reader["date_insert"]).ToString("MM-dd-yyyy");
                    listData.Add(cData);
                }
            }
            return listData;
        }
    }
}
