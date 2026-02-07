using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;

namespace Cafesystem
{
    public partial class Registerfrm : Form
    {
        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");
        public Registerfrm()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_regis_signin_Click(object sender, EventArgs e)
        {
            Form1 R_signup = new Form1();
            R_signup.Show();
            this.Hide();
        }

        private void register_showPW_CheckedChanged(object sender, EventArgs e)
        {
            Register_password.PasswordChar = register_showPW.Checked ? '\0' : '*';
            Register_Cpassword.PasswordChar = register_showPW.Checked ? '\0' : '*';

        }

        public bool emptyFields ()
        {

            if (Username_register.Text == "" || Register_password.Text == "" || Register_Cpassword.Text == "")
            {
                return true;

            } else
            {
                return false;
            }
        }
        private void btn_signup_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are requird to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();

                        string selectUsername = "SELECT * FROM users WHERE username = @usern";// LETS CHECK IF USERNAME YOU WANT TO USE IS TAKEN ALREADY.

                        using (MySqlCommand checkUsername = new MySqlCommand(selectUsername, connect))
                        {
                            checkUsername.Parameters.AddWithValue("@usern", Username_register.Text.Trim());

                            MySqlDataAdapter adapter = new MySqlDataAdapter(checkUsername);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count >= 1)
                            {
                                string usern = Username_register.Text.Substring(0,1).ToUpper() + Username_register.Text.Substring(1);
                                MessageBox.Show(usern + " is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if(Register_password.Text != Register_Cpassword.Text)
                            {
                                MessageBox.Show("Password dose not match.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (Register_password.Text.Length < 8)
                            {
                                MessageBox.Show("Invalid Password, at least 8 characters are needed.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO users (username, password, profile_image, role, status, date_reg) " +
                                    "values(@usern, @pass, @image, @role, @status,@date) ";
                                DateTime today = DateTime.Today;

                                using(MySqlCommand cmd = new MySqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@usern", Username_register.Text.Trim());
                                    cmd.Parameters.AddWithValue("@pass", Register_password.Text.Trim());
                                    cmd.Parameters.AddWithValue("@image", "");
                                    cmd.Parameters.AddWithValue("@role", "Cashier");
                                    cmd.Parameters.AddWithValue("@status", "Approval");
                                    cmd.Parameters.AddWithValue("@date", today);


                                    cmd.ExecuteNonQuery();

                                    MessageBox.Show("Registered successfully.", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    //switch form into login form
                                    Form1 form1 = new Form1();
                                    form1.Show();
                                    this.Hide();
                                }
                            }
                        }


                    }
                    catch(Exception ex) 
                    {
                        MessageBox.Show("Connection failed: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }

                }
            }

            
                
            
        }
    }
}
