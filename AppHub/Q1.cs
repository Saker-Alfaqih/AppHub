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
    public partial class Q1 : Form
    {
        public Q1()
        {
            InitializeComponent();
            //listBox1.SelectedIndexChanged += SelectedIndexChanged;
            //listBox2.SelectedIndexChanged += (s,e) => listBox2.SelectedIndex;
            //listBox3.SelectedIndexChanged += SelectedIndexChanged;
            //listBox4.SelectedIndexChanged += SelectedIndexChanged;

        }

        private void SelectedIndexChanged(object sender, EventArgs e)
        {
            //int n = ((ListBox)sender).SelectedIndex;
            //listBox1.SelectedIndex = listBox2.SelectedIndex = listBox3.SelectedIndex = listBox4.SelectedIndex = n;
        }

        
        private void button5_Click(object sender, EventArgs e)
        {
            if(textBox1.Text!=""&& textBox2.Text != "")
            {
                int n = Convert.ToInt32(textBox1.Text);
                int w = Convert.ToInt32(textBox2.Text);
                if (n > w)
                {
                    listBox1.Items.Add(n);
                    listBox2.Items.Add(w);

                }
                else
                {
                    listBox1.Items.Add(w);
                    listBox2.Items.Add(n);
                }

                listBox3.Items.Add((n * w));
                listBox4.Items.Add((n / w));


            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = listBox1.SelectedIndex;

            if (n != -1)
            {
                listBox1.Items.RemoveAt(n);
            }
             n = listBox2.SelectedIndex;

            if (n != -1)
            {
                listBox2.Items.RemoveAt(n);
            }
            n = listBox3.SelectedIndex;

            if (n != -1)
            {
                listBox3.Items.RemoveAt(n);
            }
            n = listBox4.SelectedIndex;

            if (n != -1)
            {
                listBox4.Items.RemoveAt(n);
            }


        }
        ListBox t;

        private void button2_Click(object sender, EventArgs e)
        {


            foreach (ListBox list in this.Controls.OfType<ListBox>())
            {
               for(int i = 0; i < list.Items.Count; i++)
                {
                    list.Items[i] = "";
                }
               
            }
           
        }
        Q1_t bb;
        private void button3_Click(object sender, EventArgs e)
        {
            
            if (bb == null || bb.IsDisposed)
            {
                bb = new Q1_t(listBox3.Items.Count, listBox4.Items.Count);
                bb.Show();
            }

        }
    }
}
