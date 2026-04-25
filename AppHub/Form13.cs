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
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
        int i = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (i == 1)
            {
                button1.Top -= 5;
                button2.Top += 5;
            }
           else
            {

                button1.Top += 5;
                button2.Top -= 5;
            }

            if (button1.Top >= button2.Top)
            {              
                i = 1;
                timer1.Stop();
               
            }
            if (button1.Top <= 14)
                i = 0;

        }

        private void Form13_Load(object sender, EventArgs e)
        {
          //  timer1.Interval = 900;
          // Width=button1.Left+button1.Width+10;
          // Height= button1.Bottom+40;
            label1.Text = "00";
          
        }

        int j = 0;
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (j == 100)
                j = 0;
            if (j >= 10)
            {
                label1.Text =j.ToString();
                j++;
            }
            else
            {
                label1.Text = "0" + j.ToString();
                j++;
            }


        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            timer2.Stop();
        }
    }
}
