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
    public partial class Form15 : Form
    {
        public Form15()
        {
            InitializeComponent();
        }

        private void Form15_Load(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int w = pictureBox1.Width - 1;
            int h = pictureBox1.Height - 1;
            Bitmap t = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            int y;
            for (int x = 0; x < w; x++)
            {
                t.SetPixel(x, h / 2, Color.White);
            }
            for ( y = 0; y < h; y++)
            {
                t.SetPixel(w / 2, y, Color.White);
            }
          
            for (int i = -150; i < 150; i++)
            {
                y = (int)(Math.Sin(i * Math.PI / 180) * 60);
                t.SetPixel((w / 2) + i, (h / 2) - y, Color.Yellow);
            }
            pictureBox1.Image = t;
            //int w = pictureBox1.Width - 1;
            //int h = pictureBox1.Height - 1;
            //Bitmap t = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            //int y;
            //for (int i = -150; i < 150; i++)
            //{
            //    y = (int)(Math.Sin(i * Math.PI / 180) * 60);
            //    t.SetPixel((w / 2) + i, (h / 2) - y, Color.Yellow);
            //}
            //pictureBox1.Image = t;
            //pictureBox1.Refresh();

            //Graphics g = pictureBox1.CreateGraphics();
            //g.DrawLine(new Pen(Color.White), new Point(0, h / 2), new Point(w, h / 2));
            //g.DrawLine(new Pen(Color.White), new Point(w / 2, 0), new Point(w / 2, h));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int w = pictureBox1.Width - 1;
            int h = pictureBox1.Height - 1;
            Bitmap t = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            int y;
            for (int i = -150; i < 150; i++)
            {
                y = (int)(Math.Cos(i * Math.PI / 180) * 60);
                t.SetPixel((w / 2) + i, (h / 2) - y, Color.Yellow);
            }
            pictureBox1.Image = t;
            pictureBox1.Refresh();

            Graphics g = pictureBox1.CreateGraphics();
            Pen p = new Pen(Color.White);
            g.DrawLine(p, new Point(0, h / 2), new Point(w, h / 2));
            g.DrawLine(p, new Point(w / 2, 0), new Point(w / 2, h));


        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox1.CreateGraphics().Clear(Color.Black);
        }
    }
}
