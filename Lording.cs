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
    public partial class Lording : Form
    {
        public Lording()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            panel2.Width += 6;

            if (panel2.Width >= 600)
            {
                timer1.Stop();

                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
        }
    }
}
