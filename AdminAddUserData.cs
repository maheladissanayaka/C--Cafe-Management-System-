using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace Cafesystem
{
    internal class AdminAddUserData
    {
        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");
        
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public string Role { get; set; }

        public string Status { get; set; }

        public string image { get; set; }

        public string DateRegistered { get; set; }

        public List<AdminAddUserData> usersListData()
        {
            List<AdminAddUserData> ListData = new List<AdminAddUserData>();

            if(connect.State != ConnectionState.Open)
            {
                try 
                { 
                    connect.Open();

                    string selectData = "SELECT * FROM users";

                    using(MySqlCommand cmd = new MySqlCommand(selectData, connect)) 
                    {
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            AdminAddUserData userData = new AdminAddUserData();
                            userData.ID = (int)reader["id"];
                            userData.Username = reader["username"].ToString();
                            userData.Password = reader["password"].ToString();
                            userData.Role = reader["role"].ToString();
                            userData.Status = reader["status"].ToString();
                            userData.image = reader["profile_image"].ToString();
                            userData.DateRegistered = reader["date_reg"].ToString();

                            ListData.Add(userData);
                        }
                    }
                } 
                catch (Exception ex)
                { 
                    Console.WriteLine(ex.Message);
                }
                finally 
                { 
                    connect.Close(); 
                }
            }
            return ListData;
        }
    }
}
