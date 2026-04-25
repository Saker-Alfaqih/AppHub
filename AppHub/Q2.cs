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
    public partial class Q2 : Form
    {
        public Q2()
        {
            InitializeComponent();
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (i + 1 == text.Length)
                        break;
                    string t = text[i + 1].Text;
                    text[i].Text = t;
                }
                text[text.Length-1].Text = textBox1.Text;
                int add = 0;
                foreach (TextBox t in panel1.Controls.OfType<TextBox>())
                {
                    t.Text = text[add].Text;
                    add++;
                }
            }
        }
        TextBox[] text;
        private void button6_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            if (textBox2.Text != "")
            {
                int c = Convert.ToInt32(textBox2.Text);
                if (c <= 10)
                {
                    int x = 10, y = 10;
                     text = new TextBox[c];
                    for (int i = 0; i < c; i++)
                    {
                        text[i] = new TextBox
                        {
                            Text = r.Next(0, 100).ToString(),
                            Location = new Point(x, y),
                            Size = new Size(60, 30),
                            ReadOnly = true,
                            BackColor = Color.YellowGreen,

                    };
                        y += 30;
                    }
                for (int i = 0; i < c; i++)
                {
                    text[i].Click += color_click;
                }

                    panel1.Controls.AddRange(text);
                }
            }
        }
        void  color_click(object s,EventArgs e)
        {
            if (((TextBox)s).BackColor != Color.Yellow)
                ((TextBox)s).BackColor = Color.Yellow;
            else
                ((TextBox)s).BackColor = Color.YellowGreen;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (TextBox t in panel1.Controls.OfType<TextBox>())
            {
                if (t.BackColor == Color.Yellow)
                {
                    t.Clear();
                    t.BackColor = Color.YellowGreen;
                }
                   
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (TextBox t in panel1.Controls.OfType<TextBox>())
            {
                t.Clear();
            }
        }
    }
}
