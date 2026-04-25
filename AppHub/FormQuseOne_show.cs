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
    public partial class FormQuseOne_show : Form
    {
        public FormQuseOne_show()
        {
            InitializeComponent();
        }

        private void FormQuseOne_show_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (fileListBox1.SelectedIndex > -1)
            {
                string ph = fileListBox1.Path + "//" + fileListBox1.FileName;
                FormQuzeOneShowPhoto quzeOneShowPhoto = new FormQuzeOneShowPhoto(ph);
                quzeOneShowPhoto.Show();
            }
        }

        public void setPhotos(string[] p)
        {
            panel1.Controls.Clear();
           PictureBoxShape[] picture = new PictureBoxShape[p.Length];
            int  y = 10;
            for (int i = 0; i < p.Length; i++)
            {
                 picture[i] = new PictureBoxShape(this);
                picture[i].Image = Image.FromFile(p[i]);
                picture[i].Location = new Point(10, y);
                y += picture[i].Height;
                picture[i].Width = panel1.Width - 10;
                picture[i].SizeMode = PictureBoxSizeMode.StretchImage;

            }
            panel1.Controls.AddRange(picture);
        }

        private void driveListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dirListBox1.Path = driveListBox1.Drive;
        }

        private void dirListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fileListBox1.Path = dirListBox1.Path;
        }
    }
}
