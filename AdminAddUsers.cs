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
using System.IO;

namespace Cafesystem
{
    public partial class AdminAddUsers : UserControl
    {
        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");
        public AdminAddUsers()
        {
            InitializeComponent();

            displayAddUserData();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayAddUserData();
        }

        public void displayAddUserData()
        {
            AdminAddUserData userData = new AdminAddUserData();
            List<AdminAddUserData> listData = userData.usersListData();

            dataGridView1.DataSource = listData;
        }
        public bool emptyfields()
        {
            if (adminAddUsers_username.Text == "" || adminAddUsers_password.Text == "" || 
                adminAddUsers_role.Text == "" || adminAddUsers_status.Text == ""
                || adminAddUsers_imageView.Image == null)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        private void adminAddUsers_addbtn_Click(object sender, EventArgs e)
        {
            if(emptyfields())
            {
                MessageBox.Show("All field are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State == ConnectionState.Closed) 
                {
                    try
                    {
                        connect.Open();

                        // CHECK USERNAME IF EXISTING ALREADY
                        string selectUsern = "SELECT * FROM users WHERE username = @usern";

                        using(MySqlCommand checkUsern =  new MySqlCommand(selectUsern, connect))
                        {
                            checkUsern.Parameters.AddWithValue("@usern", adminAddUsers_username.Text.Trim());

                            MySqlDataAdapter adapter = new MySqlDataAdapter(checkUsern);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if (table.Rows.Count >= 1)
                            {
                                string usern = adminAddUsers_username.Text.Substring(0,1).ToUpper() + adminAddUsers_username.Text.Substring(1);
                                MessageBox.Show(usern + "is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO users (username, password, profile_image, role, status, date_reg) " +
                                    "VALUES (@usern, @pass, @image, @role, @status, @date)";
                                DateTime today = DateTime.Today;

                                string path = Path.Combine(@"E:\C# cafe\Cafesystem\Cafesystem\user_directory\", adminAddUsers_username.Text.Trim() + ".jpg");


                                string directoryPath = Path.GetDirectoryName(path);

                                if (!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);
                                }
                                File.Copy(adminAddUsers_imageView.ImageLocation, path, true);

                                using(MySqlCommand cmd = new MySqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@usern", adminAddUsers_username.Text.Trim());
                                    cmd.Parameters.AddWithValue("@pass", adminAddUsers_password.Text.Trim());
                                    cmd.Parameters.AddWithValue("@image", path);
                                    cmd.Parameters.AddWithValue("@role", adminAddUsers_role.Text.Trim());
                                    cmd.Parameters.AddWithValue("@status", adminAddUsers_status.Text.Trim());
                                    cmd.Parameters.AddWithValue("@date", today);

                                    cmd.ExecuteNonQuery();
                                    clearfields();

                                    MessageBox.Show("Added successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    displayAddUserData();
                                }
                            }
                        }
                    }
                    catch (Exception ex) 
                    {
                        MessageBox.Show("Connection Failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }

        private void adminAddUsers_importbtn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files (*.jpg; *png|*jpg;*png)";
                string imagePath = "";

                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = dialog.FileName;
                    adminAddUsers_imageView.ImageLocation = imagePath;
                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Error:" +ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int id = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            id = (int)row.Cells[0].Value;
            adminAddUsers_username.Text = row.Cells[1].Value.ToString();
            adminAddUsers_password.Text = row.Cells[2].Value.ToString();
            adminAddUsers_role.Text = row.Cells[3].Value.ToString();
            adminAddUsers_status.Text = row.Cells[4].Value.ToString();

            string imagePath = row.Cells[5].Value.ToString();

            try
            {
                if (imagePath != null)
                {
                    adminAddUsers_imageView.Image = Image.FromFile(imagePath);
                }
                else
                {
                    adminAddUsers_imageView.Image = null;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("No Image :3", "Errror Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void adminAddUsers_updatebtn_Click(object sender, EventArgs e)
        {
            if (emptyfields())
            {
                MessageBox.Show("All field are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to Update Username: " + adminAddUsers_username.Text.Trim() 
                    + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question); 

                if(result == DialogResult.Yes)
                {
                    if (connect.State != ConnectionState.Open)
                    {
                        try
                        {
                            connect.Open();

                            string updateData = "UPDATE users SET username = @usern, password = @pass, role = @role, status = @status WHERE id = @id ";

                            

                            using (MySqlCommand cmd = new MySqlCommand(updateData,connect))
                            {
                                cmd.Parameters.AddWithValue("@usern", adminAddUsers_username.Text.Trim());
                                cmd.Parameters.AddWithValue("@pass", adminAddUsers_password.Text.Trim());
                                cmd.Parameters.AddWithValue("@role", adminAddUsers_role.Text.Trim());
                                cmd.Parameters.AddWithValue("@status", adminAddUsers_status.Text.Trim());
                                cmd.Parameters.AddWithValue("@id", id);

                                cmd.ExecuteNonQuery();

                                clearfields();

                                MessageBox.Show("Updated Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                displayAddUserData();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Connection failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);    
                        }
                        finally
                        {
                            connect.Close();
                        }
                    }
                }

                
            }
        }

        public void clearfields()
        {
            adminAddUsers_username.Text = "";
            adminAddUsers_password.Text = "";
            adminAddUsers_role.SelectedIndex = -1;
            adminAddUsers_status.SelectedIndex = -1;
            adminAddUsers_imageView.Image = null;
        }

        private void adminAddUsers_clearbtn_Click(object sender, EventArgs e)
        {
            clearfields();
        }

        private void adminAddUsers_deletebtn_Click(object sender, EventArgs e)
        {
            if (emptyfields())
            {
                MessageBox.Show("All field are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult result = MessageBox.Show("Are you sure you want to Delete Username: " + adminAddUsers_username.Text.Trim()
                    + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (connect.State != ConnectionState.Open)
                    {
                        try
                        {
                            connect.Open();

                            string deleteData = "DELETE FROM users WHERE id = @id";

                            using (MySqlCommand cmd = new MySqlCommand(deleteData, connect))
                            {
               
                                cmd.Parameters.AddWithValue("@id", id);

                                cmd.ExecuteNonQuery();

                                clearfields();

                                MessageBox.Show("deleted Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                displayAddUserData();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Connection failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
}
