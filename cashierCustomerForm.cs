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
    public partial class cashierCustomerForm : UserControl
    {
        public cashierCustomerForm()
        {
            InitializeComponent();

            displayCustomerData();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayCustomerData();
        }

        public void displayCustomerData()
        {
            customersData cData = new customersData();

            List<customersData> listData = cData.allCustomerData();

            datagridview1.DataSource = listData;
        }

        
    }
}
