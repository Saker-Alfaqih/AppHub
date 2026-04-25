using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHub
{
    public partial class Q1_t : Form
    {
        int m, d;
        public Q1_t(int b,int p)
        {
            InitializeComponent();
            m = b;
            d= p;

        }

        private void Q1_t_Load(object sender, EventArgs e)
        {
            linkLabel1.Text = "multe " + m.ToString();
            linkLabel2.Text = "div " + d.ToString();

        }
    }
}
