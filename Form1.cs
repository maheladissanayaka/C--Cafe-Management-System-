using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Cafesystem
{
    public partial class Form1 : Form
    {
        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");
        public Form1()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            Registerfrm register = new Registerfrm();
            register.Show();
            this.Hide();

        }

        private void Signin_showPW_CheckedChanged(object sender, EventArgs e)
        {
            Password_signin.PasswordChar = Signin_showPW.Checked ? '\0' : '*';   
        }

        public bool emptyFields()
        {
            if(Username_signin.Text == "" ||  Password_signin.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    connect.Open();
                    string selectAccount = "SELECT COUNT(*) FROM users WHERE username = @usern AND password = @pass AND status = @status";

                    using (MySqlCommand cmd = new MySqlCommand(selectAccount, connect))
                    {
                        cmd.Parameters.AddWithValue("@usern", Username_signin.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", Password_signin.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", "Active");

                        int rowCount = Convert.ToInt32(cmd.ExecuteScalar());

                        if (rowCount > 0)
                        {
                            string selectRole = "SELECT role FROM users WHERE username = @usern AND password = @pass";
                            using (MySqlCommand getRole = new MySqlCommand(selectRole, connect))
                            {
                                getRole.Parameters.AddWithValue("@usern", Username_signin.Text.Trim());
                                getRole.Parameters.AddWithValue("@pass", Password_signin.Text.Trim());

                                string userRole = getRole.ExecuteScalar() as string;

                                MessageBox.Show("Login successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                if (userRole == "Admin")
                                {
                                    AdminMainForm adminForm = new AdminMainForm();
                                    adminForm.Show();
                                    this.Hide();
                                }
                                else if (userRole == "Cashier")
                                {
                                    CashierMainForm cashierForm = new CashierMainForm();
                                    cashierForm.Show();
                                    this.Hide();
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Incorrect Username/Password or there's no Admin's Approval.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            // Clear the password field
                            Password_signin.Clear();
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("MySQL Connection Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }

    }
}
