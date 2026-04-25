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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        bool ISstring(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if ((text[i] < 'a' || text[i] > 'z') &&( text[i] < 'A' || text[i] > 'Z'))
                    return false;
            }
            return true;
        }
        bool ISnumber(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if ((text[i] < '0' || text[i] > '9') && (text[i] != '-'))
                    return false;
            }
            return true;
        }
        //string ISnumbe(string text)
        //{
        //    int j=0;
        //    string k =" ";
        //    for (int i = 0; i < text.Length; i++)
        //    {
        //        if (text[i] >= '0' && text[i] <= '9')
        //            k += text[i].ToString();
                    
        //    }
        //    return k;
        //}
        private void button1_Click(object sender, EventArgs e)
        {
            int x=Convert.ToInt32(textBox1.Text);
             int y=Convert.ToInt32(textBox2.Text);

            label9.Text = (x + y).ToString();
            label10.Text = (x-y).ToString();
            label11.Text = (x*y).ToString();
            label12.Text = (x/y).ToString();
            if (x > y)
            {
                label13.Text = x.ToString();
                label14.Text = y.ToString();
            }
            else
            {
                label13.Text = y.ToString();
                label14.Text = x.ToString();
            }



        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //if (!ISstring(textBox1.Text))
                
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Panel p in this.Controls.OfType<Panel>())
            {
                foreach (Label l in p.Controls.OfType<Label>())
                {
                    if (ISnumber(l.Text))
                        l.Text = null;
                }
            }
            textBox1.Text = null;
            textBox2.Text = null;
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
           // ListBox p;
            int i = 0;
            //foreach (ListBox p in this.Controls.OfType<ListBox>())
            //{
            //    p.Items[i] = null;
            //    i++;
            //}
            if (button3.Text == "<")
            {
                panel1.Visible = true;
                panel2.Visible = true;
                panel3.Left = panel3.Right + 30;
                Width = panel3.Right + 30;
                button3.Text = ">";
            }
            else
            {
                button3.Text = "<";
                panel3.Left = 15;
                panel2.Visible = false;
                panel1.Visible = false;
                Width = panel3.Right + 30;
            }
        }

        private void Form14_Load(object sender, EventArgs e)
        {
            
                panel3.Left = 15;
                panel2.Visible = false;
                panel1.Visible = false;
                Width = panel3.Right + 30;
            
        }

        string[] b = new string[10];
        int i = 0;
        void add(string t)
        {
            listBox2.Items.RemoveAt(0);
            listBox2.Items.Add(t);
        }
        private void button4_Click(object sender, EventArgs e)
        {

            
                for (int i = 0; i < listBox1.Items.Count; i++)
                {
                    if (listBox2.Items.Count >= 10)
                    {
                    add(listBox1.Items[i].ToString());
                    }
                    else
                    {
                        listBox2.Items.Add(listBox1.Items[i]);
                    }
                }
            
            //if (i == 10)
            //{
            //    //textBox3.Clear();
            //    //int j;
            //    //for ( j = 0; j < 9; j++)
            //    //{
            //    //    b[j] = b[j+ 1];
            //    //    textBox3.Text += b[j] + "\r\n" ;

            //    //}
            //    //b[j] = "5+5";
            //    //textBox3.Text += b[j];
            //    int n = textBox3.Text.IndexOf("\r\n",0);
            //    textBox3.Text = textBox3.Text.Remove(0, textBox3.TextLength-n-1);
            //    i--;
            //  //  textBox3.Text += "55\r\n";
            //}
            //else
            //{
            //    textBox3.Text += "1+2\r\n";
            //   // b[i] = "1+2";
            //    i++;
            //}

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            Random R = new Random();

            for (int i = 0; i < 10; i++)
            {
                string n = R.Next(1, 100).ToString();
                listBox1.Items.Add(n);

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (listBox2.Items.Count >= 10)
            {
                listBox2.Items.RemoveAt(0);
                listBox2.Items.Add(textBox4.Text);
            }
            else
            {
                listBox2.Items.Add(textBox4.Text);
            }
        }
    }
}
