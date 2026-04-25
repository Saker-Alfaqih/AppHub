using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;


namespace AppHub
{

    public partial class Form21 : Form
    {
        
        public Form21()
        {
            InitializeComponent();
            this.KeyPreview = true;
            
        }


        private void Form21_Load(object sender, EventArgs e)
        {
           



        }

     
        private void button3_Click(object sender, EventArgs e)
        {
           



        }

        private void button3_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void button3_Resize(object sender, EventArgs e)
        {
            // button3.Size = new Size(button3.Width, button3.Height);
            
        }

        private void Form21_Resize(object sender, EventArgs e)
        {
            button3.Size = new Size(this.Width/2, this.Height / 2);
        }
    }
}
