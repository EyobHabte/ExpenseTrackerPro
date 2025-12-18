using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace ExpenseTrackerPro
{
    internal class wishListData
    {
        public int ID { get; set; }
        public string Item { get; set; }
        public string Categeory { get; set; }
        public float Cost { get; set; }
       
      
        public string Description { get; set; }
        public List<wishListData> wishlsData()
        {
            List<wishListData> listData = new List<wishListData>();
            SqlConnection con = new DBConnection().openConnection();
            string selectData = "SELECT * FROM wishlist1";
            using (SqlCommand cmd = new SqlCommand(selectData, con))
            {

                SqlDataReader reader = cmd.ExecuteReader();
           
                while (reader.Read())
                {
                    wishListData wData = new wishListData();
                    wData.ID = (int)reader["id"];
                    wData.Item = reader["item"].ToString();
                    wData.Categeory = reader["category"].ToString();
                    wData.Cost = Convert.ToSingle(reader["cost"]);
                    
                    wData.Description = reader["description"].ToString();
                    listData.Add(wData);
                }
            }
            return listData;
        }
    }
}
