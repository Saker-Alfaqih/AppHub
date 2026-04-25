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
    public partial class Form17 : Form
    {
        public Form17()
        {
            InitializeComponent();
            panel1.AllowDrop = true;
            
        }

        private void driveListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dirListBox1.Path = driveListBox1.Drive;
        }

        private void dirListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fileListBox1.Path = dirListBox1.Path;
        }

        private void fileListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           // pictureBox1.Image = Image.FromFile(fileListBox1.Path+"\\"+fileListBox1.FileName);
        }

        private void fileListBox1_MouseDown(object sender, MouseEventArgs e)
        {
           string p= fileListBox1.Path + "\\" + fileListBox1.FileName;
         //   MessageBox.Show(p);
            fileListBox1.DoDragDrop(p, DragDropEffects.Copy);
        }

        private void panel1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void panel1_DragDrop(object sender, DragEventArgs e)
        {
            pictureBox1.Image = Image.FromFile(e.Data.GetData(DataFormats.Text).ToString());
        }

        private void Form17_Load(object sender, EventArgs e)
        {
           
        }
    }
}
