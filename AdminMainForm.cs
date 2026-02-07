using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafesystem
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to Exit?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void logout_btn_Click(object sender, EventArgs e)
        {
            DialogResult chack = MessageBox.Show("Are you sure to Sign out?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (chack == DialogResult.Yes)
            {
                Form1 loginform = new Form1();
                loginform.Show();

                this.Hide();
            }
        }

        private void dashboard_btn_Click(object sender, EventArgs e)
        {
            adminDashboardForm1.Visible = true;
            adminAddUsers1.Visible = false;
            adminAddProducts1.Visible = false;
            cashierCustomerForm1.Visible = false;

            AdminDashboardForm adFrom = adminDashboardForm1 as AdminDashboardForm;

            if(adFrom != null)
            {
                adFrom.refreshData();
            }
        }

        private void addCashier_btn_Click(object sender, EventArgs e)
        {
            adminDashboardForm1.Visible = false;
            adminAddUsers1.Visible = true;
            adminAddProducts1.Visible = false;
            cashierCustomerForm1.Visible = false;

            AdminAddUsers adUsers = adminAddUsers1 as AdminAddUsers;

            if (adUsers != null)
            {
                adUsers.refreshData();
            }
        }

        private void addProduct_btn_Click(object sender, EventArgs e)
        {
            adminDashboardForm1.Visible = false;
            adminAddUsers1.Visible = false;
            adminAddProducts1.Visible = true;
            cashierCustomerForm1.Visible = false;

            AdminAddProducts adProducts = adminAddProducts1 as AdminAddProducts;

            if (adProducts != null)
            {
                adProducts.refreshData();
            }
        }

        private void customers_btn_Click(object sender, EventArgs e)
        {
            adminDashboardForm1.Visible = false;
            adminAddUsers1.Visible = false;
            adminAddProducts1.Visible = false;
            cashierCustomerForm1.Visible = true;

            cashierCustomerForm caCustForm = cashierCustomerForm1 as cashierCustomerForm;

            if (caCustForm != null)
            {
                caCustForm.refreshData();
            }
        }
    }
}
