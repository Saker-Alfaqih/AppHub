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
    public partial class ProsscesingText : Form
    {
        public ProsscesingText()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text.ToUpper();
            
         
            int w = 1,l=0;
            for(int i = 0; i < textBox1.TextLength; i++)
            {
                if (textBox1.Text[i] != ' ' && textBox1.Text[i] != '\n' && textBox1.Text[i] != '\r')
                    l++;
                if((textBox1.Text[i]==' '&& textBox1.Text[i+1] != ' ')||(textBox1.Text[i] == '\n'&& textBox1.Text[i+1] !=' '))
                {
                   w++;
                    
                }
            }
            //label1.Text = textBox1.Text.Split(new char[] { ' ', '\n', '\r','\t' }).Length.ToString();
            label1.Text = w.ToString();
            label2.Text = l.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0)
            {
                textBox1.Copy();
            }
            if (textBox2.SelectionLength > 0)
            {
                textBox2.Copy();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.SelectionLength > 0)
            {
                textBox2.Paste(textBox1.SelectedText); 
            }
            if (textBox2.SelectionLength > 0)
            {
                textBox1.Paste(textBox2.SelectedText);
            }
        }
    }
}
