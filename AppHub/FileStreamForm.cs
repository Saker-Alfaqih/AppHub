using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace AppHub
{
    public partial class FileStreamForm : Form
    {
        public FileStreamForm()
        {
            InitializeComponent();
        }

        private void FileStreamForm_Load(object sender, EventArgs e)
        {
            
            StreamReader r = new StreamReader("ftext.txt");
            string m = r.ReadLine();
            if(m!=null)
            this.Location = new Point(Convert.ToInt32(m), Convert.ToInt32(r.ReadLine()));
            r.Close();

            this.FormClosed += (ss, ee) => {
                StreamWriter w = new StreamWriter("ftext.txt");

                w.WriteLine(this.Location.X); 
                w.WriteLine(this.Location.Y);
                w.Close();
            };
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //w.WriteLine(this.Location.X);
            //w.WriteLine(this.Location.Y);
          

            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          //  FileStream p = new FileStream("ftext.txt",);
            
            StreamReader r = new StreamReader("ftext.txt");
            string b;
            //while((b= r.ReadLine())!=null)
            //        textBox2.Text+=b;
            //MessageBox.Show(r.ReadLine());
            //MessageBox.Show(r.ReadLine());
            MessageBox.Show(r.ReadToEnd());


            r.Close();
        }
    }
}
