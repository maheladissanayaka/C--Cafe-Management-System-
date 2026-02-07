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
using System.Drawing.Printing;

namespace Cafesystem
{

    public partial class cashierOrderForm : UserControl
    {
        public static int getCustID;

        MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';");
        public cashierOrderForm()
        {
            InitializeComponent();

            displayAvailableProds();
            displayAllOrders();
            displayTotalPrice();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayAvailableProds();
            displayAllOrders();
            displayTotalPrice();
        }

        public void displayAvailableProds()
        {
            AdminAddProductsData allProds = new AdminAddProductsData();

            List<AdminAddProductsData> listData = allProds.availableProductsData();

            cashierOrderForm_menuTable.DataSource = listData;
        }

        public void displayAllOrders()
        {
            cashierOrderData allOrders = new cashierOrderData();

            List<cashierOrderData> listData = allOrders.orderListData();

            cashierOrderForm_orderTable.DataSource = listData;
        }

        private float totalPrice;
        public void displayTotalPrice()
        {
            IDGenerator();
            if (connect.State == ConnectionState.Closed)
            {
                try 
                { 
                    connect.Open();
                    string selectData = "SELECT SUM(prod_price) FROM orders WHERE customer_id = @custID";

                    using (MySqlCommand cmd = new MySqlCommand(selectData, connect))
                    {
                        cmd.Parameters.AddWithValue("@custID", idGen);

                        object result = cmd.ExecuteScalar();

                        totalPrice = Convert.ToSingle(result);

                        cashierOrderForm_orderPrice.Text = totalPrice.ToString();
                    }
                } 
                catch (Exception ex) 
                {
                    Console.WriteLine(ex.ToString());
                }
                finally
                {
                    connect.Close();
                }
            }
        }

        private void cashierOrderForm_addBtn_Click(object sender, EventArgs e)
        {
            IDGenerator();

            if(cashierOrderForm_type.SelectedIndex == -1 || cashierOrderForm_productID.SelectedIndex == -1 
                || cashierOrderForm_productName.Text == "" || cashierOrderForm_quantity.Value == 0 
                || cashierOrderForm_price.Text == "")
            {
                MessageBox.Show("Please select the product first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    { 
                        connect.Open();

                        float getPrice = 0;
                        string selectOrder = "SELECT * FROM products WHERE prod_id = @prodID";

                        using(MySqlCommand getOrder = new MySqlCommand(selectOrder, connect))
                        {
                            getOrder.Parameters.AddWithValue("@prodID", cashierOrderForm_productID.Text.Trim());

                            using(MySqlDataReader reader = getOrder.ExecuteReader())
                            {
                                if(reader.Read())
                                {
                                    object rawValue = reader["prod_price"];
                                    if(rawValue != DBNull.Value)
                                    {
                                        getPrice = Convert.ToSingle(rawValue);
                                    }
                                }
                            }
                        }

                        string insertOrder = "INSERT INTO orders (customer_id, prod_id, prod_name, prod_type, prod_price, order_date, qty)" +
                            "VALUES(@customerID, @prodID, @prodName, @prodType, @prodPrice, @orderDate,@qty)";

                        DateTime today = DateTime.Today;

                        using (MySqlCommand cmd = new MySqlCommand(insertOrder, connect))
                        {
                            cmd.Parameters.AddWithValue("@customerID", idGen);
                            cmd.Parameters.AddWithValue("@prodID", cashierOrderForm_productID.Text.Trim());
                            cmd.Parameters.AddWithValue("@prodName", cashierOrderForm_productName.Text.Trim());
                            cmd.Parameters.AddWithValue("@prodType", cashierOrderForm_type.Text.Trim());

                            float totalPrice = (getPrice * (int)cashierOrderForm_quantity.Value);

                            cmd.Parameters.AddWithValue("@prodPrice", totalPrice);
                            cmd.Parameters.AddWithValue("@orderDate", today);
                            cmd.Parameters.AddWithValue("@qty", cashierOrderForm_quantity.Value);

                            cmd.ExecuteNonQuery();

                            displayTotalPrice();
                            displayAllOrders();
                        }
                    } 
                    catch (Exception ex) 
                    {
                        MessageBox.Show("Connection failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally 
                    { 
                        connect.Close() ;
                    }
                }
            }
        }

        private int idGen = 0;

        public void IDGenerator()
        {
            using (MySqlCommand cmd = new MySqlCommand($"Server = localhost;Database=cafesystem;user ID='root'; password='';")) ;
            
            {
                try
                {
                    connect.Open();
                    string selectID = "SELECT MAX(customer_id) FROM customers";

                    using (MySqlCommand cmd = new MySqlCommand(selectID, connect))
                    {
                        object result = cmd.ExecuteScalar();

                        if (result != DBNull.Value)
                        {
                            int temp = Convert.ToInt32(result);

                            if (temp == 0)
                            {
                                idGen = 1;
                            }
                            else
                            {
                                idGen = temp + 1;
                            }
                        }
                        else
                        {
                            idGen = 1;
                        }
                        getCustID = idGen;
                    }
                }
                catch (Exception ex)
                {
                   
                }
                finally
                {
                    connect.Close() ;
                }
                
            }

            
        }
       

        private void cashierOrderForm_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            cashierOrderForm_productID.SelectedIndex = -1;
            cashierOrderForm_productID.Items.Clear();
            cashierOrderForm_productName.Text = "";
            cashierOrderForm_price.Text = "";

            string selectedValue = cashierOrderForm_type.SelectedItem as string;

            if(connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();

                    if(selectedValue != null)
                    {
                        try
                        {
                            string selectData = $"SELECT * FROM products WHERE prod_type = '{selectedValue}' AND prod_status = @status AND date_delete IS NULL";

                            using(MySqlCommand cmd = new MySqlCommand(selectData, connect))
                            {
                                cmd.Parameters.AddWithValue("@status", "Available");
                                using(MySqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while(reader.Read())
                                    {
                                        string value = reader["prod_id"].ToString();

                                        cashierOrderForm_productID.Items.Add(value);
                                    }
                                }
                            }
                        }
                        catch(Exception exx) 
                        {
                            MessageBox.Show("Error: " + exx, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
                catch(Exception ex) 
                {
                    MessageBox.Show("Failed Connection: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }

        private void cashierOrderForm_productID_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedValue = cashierOrderForm_productID.SelectedItem as string;

            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();

                    if (selectedValue != null)
                    {
                        try
                        {
                            string selectData = $"SELECT * FROM products WHERE prod_id = '{selectedValue}' AND prod_status = @status AND date_delete IS NULL";

                            using (MySqlCommand cmd = new MySqlCommand(selectData, connect))
                            {
                                cmd.Parameters.AddWithValue("@status", "Available");
                                using (MySqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string prodName = reader["prod_name"].ToString();
                                        string prodPrice = reader["prod_price"].ToString() ;

                                        cashierOrderForm_productName.Text = prodName;
                                        cashierOrderForm_price.Text = prodPrice;


                                    }
                                }
                            }
                        }
                        catch (Exception exx)
                        {
                            MessageBox.Show("Error: " + exx, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed Connection: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }

        private void cashierOrderForm_amount_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter) // Check if the Enter key is pressed
            {
                try
                {
                    // Convert the text in the amount field to a float
                    float getAmount = Convert.ToSingle(cashierOrderForm_amount.Text);

                    // Calculate the change
                    float getChange = (getAmount - totalPrice);

                    // If the change is negative or zero, clear both fields
                    if (getChange <= 0)
                    {
                        cashierOrderForm_amount.Text = "";
                        cashierOrderForm_change.Text = "";
                    }
                    else // If the change is positive, display it in the change field
                    {
                        cashierOrderForm_change.Text = getChange.ToString();
                    }
                }
                catch (Exception ex) // Catch any exceptions, usually due to invalid input
                {
                    // Show an error message
                    MessageBox.Show("Invalid input. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // Clear both fields
                    cashierOrderForm_amount.Text = "";
                    cashierOrderForm_change.Text = "";
                }
            }
        }

        private void cashierOrderForm_payBtn_Click(object sender, EventArgs e)
        {
            if (cashierOrderForm_amount.Text == "" || cashierOrderForm_orderTable.Rows.Count < 0)
            {
                MessageBox.Show("Something went wrong", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(MessageBox.Show("Are you sure for paying?", "Confirmation Message"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    
                    
                        try
                        {
                            using (MySqlConnection connect = new MySqlConnection($"Server = localhost;Database=cafesystem;user ID='root'; password='';"))
                            {
                                connect.Open();

                                 IDGenerator();
                                 

                            string insertData = "INSERT INTO customers (customer_id, total_price, date, amount, change1) " +
                                    "VALUES(@custID,@totalPrice, @date, @amount, @change)";

                                DateTime today = DateTime.Today;

                                using (MySqlCommand cmd = new MySqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@custID", idGen);
                                    cmd.Parameters.AddWithValue("@totalPrice", totalPrice);
                                    cmd.Parameters.AddWithValue("@date", today);
                                    cmd.Parameters.AddWithValue("@amount", float.Parse(cashierOrderForm_amount.Text.Trim()));
                                    cmd.Parameters.AddWithValue("@change", float.Parse(cashierOrderForm_change.Text.Trim()));


                                    cmd.ExecuteNonQuery();
                                    


                                MessageBox.Show("Paid Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                

                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Connection failed" +ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            connect.Close();
                        }
                    
                }
            }
            displayTotalPrice();
        }

        private int rowIndex = 0;
        private void cashierOrderForm_receiptBtn_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new PrintEventHandler(printDocument1_BeginPrint);

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            displayTotalPrice();

            float y = 0;
            int count = 0;
            int colWidth = 120;
            int headerMargin = 10;
            int tableMargin = 20;

            Font font = new Font("Arial", 12);
            Font bold = new Font("Arial", 12, FontStyle.Bold);
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font labelFont = new Font("Arial", 14, FontStyle.Bold);

            float margin = e.MarginBounds.Top;

            StringFormat alignCenter = new StringFormat();
            alignCenter.Alignment = StringAlignment.Center;
            alignCenter.LineAlignment = StringAlignment.Center;

            string headerText = "\nDeep Cafe Shop\n\n\n";
            y = (margin + count * headerFont.GetHeight(e.Graphics) + headerMargin);
            e.Graphics.DrawString(headerText, headerFont, Brushes.Black, e.MarginBounds.Left
                + (cashierOrderForm_orderTable.Columns.Count / 2) * colWidth, y, alignCenter);

            count++;
            y += tableMargin;

            string[] header = { "CID", "ProdID", "ProdName", "ProdType", "Qty", "Price" };

            for(int i = 0; i < header.Length; i++)
            {
                y = margin + count * bold.GetHeight(e.Graphics) + tableMargin;
                e.Graphics.DrawString(header[i], bold, Brushes.Black, e.MarginBounds.Left + i * colWidth, y, alignCenter);
            }
            count++;

            float rSpace = e.MarginBounds.Bottom - y;

            while(rowIndex < cashierOrderForm_orderTable.Rows.Count)
            {
                DataGridViewRow row = cashierOrderForm_orderTable.Rows[rowIndex];

                for(int i = 0; i < cashierOrderForm_orderTable.Columns.Count; i++)
                {
                    object cellValue = row.Cells[i].Value;
                    string cell = (cellValue != null) ? cellValue.ToString() : string.Empty;

                    y = margin + count * font.GetHeight(e.Graphics) + tableMargin;
                    e.Graphics.DrawString(cell, font, Brushes.Black, e.MarginBounds.Left + i * colWidth, y, alignCenter);

                }
                count++;
                rowIndex++;

                if(y + font.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            int labelMargin = (int)Math.Min(rSpace, 90);

            DateTime today = DateTime.Now;

            float labelX = e.MarginBounds.Right - e.Graphics.MeasureString("--------------------------", labelFont).Width;

            y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
            e.Graphics.DrawString("Total Price: \tRs" + totalPrice + "\nAmount: \tRs" 
                + cashierOrderForm_amount.Text + "\n\t\t------------\nChange: \tRs" + cashierOrderForm_change.Text, labelFont, Brushes.Black, labelX, y);

            labelMargin = (int)Math.Min(rSpace, -40);

            string labelText = today.ToString();
            y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
            e.Graphics.DrawString(labelText, labelFont, Brushes.Black
                , e.MarginBounds.Right - e.Graphics.MeasureString("--------------------------", labelFont).Width, y);
        }

        public void clearFields()
        {
            cashierOrderForm_type.SelectedIndex = -1;
            cashierOrderForm_productName.Text = "";
            cashierOrderForm_price.Text = "0";
            cashierOrderForm_productID.SelectedIndex = -1;
            cashierOrderForm_orderPrice.Text = "0";
            cashierOrderForm_amount.Text = "";
            cashierOrderForm_change.Text = "0";
            cashierOrderForm_quantity.Value = 0 ;

        }
        private void cashierOrderForm_clearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void cashierOrderForm_removeBtn_Click(object sender, EventArgs e)
        {
            
            
                if (cashierOrderForm_orderTable.SelectedRows.Count > 0) // Check if any row is selected
                {
                    DataGridViewRow selectedRow = cashierOrderForm_orderTable.SelectedRows[0]; // Get the first selected row

                    // Extract order details from the selected row
                    string orderId = selectedRow.Cells["OrderID_Column_Name"].Value.ToString(); // Replace "OrderID_Column_Name" with the actual name of the column containing the order ID
                                                                                                // You need to replace "OrderID_Column_Name" with the actual name of the column containing the order ID in your DataGridView.

                    // Construct the DELETE query
                    string deleteQuery = "DELETE FROM orders WHERE customer_id = @Id";

                    // Execute the DELETE query
                    try
                    {
                        connect.Open();
                        using (MySqlCommand cmd = new MySqlCommand(deleteQuery, connect))
                        {
                            cmd.Parameters.AddWithValue("@Id", orderId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }

                    // Refresh the order table
                    displayAllOrders();
                }
                else
                {
                    MessageBox.Show("Please select a row to remove.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            

        }
    }
}
