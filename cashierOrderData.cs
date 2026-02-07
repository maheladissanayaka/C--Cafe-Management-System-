using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace Cafesystem
{
    internal class cashierOrderData
    { 
        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");
        public int CID { get; set; }
        public string ProdID { get; set; }
        public string ProdName { get; set; }
        public string ProdType { get; set; }
        public int Qty { get; set; }
        public string Price { get; set; }

        public List<cashierOrderData> orderListData()
        {
            List<cashierOrderData> listData = new List<cashierOrderData>();

            if(connect.State == ConnectionState.Closed)
            {
                try 
                { 
                    connect.Open();

                    int custID = 0;
                    string selectCustData = "SELECT MAX(customer_id) FROM orders";

                    using(MySqlCommand getCustData = new MySqlCommand(selectCustData, connect))
                    {
                        object result = getCustData.ExecuteScalar();

                        if (result != DBNull.Value)
                        {
                            int temp = Convert.ToInt32(result);

                            if(temp == 0)
                            {
                                custID = 1;
                            }
                            else
                            {
                                custID = temp;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error ID");
                        }
                    }
                    

                    /////////////////////////////
                    string selectOrders = "SELECT * FROM orders WHERE customer_id = @customerID";

                    using(MySqlCommand cmd = new MySqlCommand(selectOrders, connect))
                    {
                        cmd.Parameters.AddWithValue("@customerID", custID);

                        MySqlDataReader reader = cmd.ExecuteReader();
                        
                            while (reader.Read())
                            {
                                cashierOrderData coData = new cashierOrderData();

                                coData.CID = (int)reader["customer_id"];
                                coData.ProdID = reader["prod_id"].ToString();
                                coData.ProdName = reader["prod_name"].ToString();
                                coData.ProdType = reader["prod_type"].ToString();
                                coData.Qty = (int)reader["qty"];
                                coData.Price = reader["prod_price"].ToString();

                                listData.Add(coData);
                            }
                        
                    }
                } 
                catch (Exception ex)
                {
                    Console.WriteLine("Connection Failed" + ex);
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
