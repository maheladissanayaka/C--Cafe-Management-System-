using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace Cafesystem
{
    internal class customersData
    {
        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");

        public int CustomerID { get; set; }
        public string TotalPrice { get; set; }
        public string Amount { get; set; }
        public string Change { get; set; }
        public string Date { get; set; }

        public List<customersData> allCustomerData()
        {
            List<customersData> listData = new List<customersData>();

            if(connect.State == ConnectionState.Closed)
            {
                try
                { 
                    connect.Open();

                    string selectData = "SELECT * FROM customers";

                    using (MySqlCommand cmd = new MySqlCommand(selectData, connect))
                    {
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            customersData cData = new customersData();

                            cData.CustomerID = (int)reader["customer_id"];
                            cData.TotalPrice = reader["total_price"].ToString();
                            cData.Amount = reader["amount"].ToString();
                            cData.Change = reader["change1"].ToString();
                            cData.Date = reader["date"].ToString();

                            listData.Add(cData);
                        }
                    }
                } 
                catch (Exception ex) 
                {
                    Console.WriteLine("Failed Connection" + ex);   
                }
                finally 
                { 
                    connect.Close(); 
                }
            }
            return listData;
        }

    }
}
