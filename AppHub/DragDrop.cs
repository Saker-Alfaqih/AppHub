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
    public partial class DragDrop : Form
    {
        DragDropType DropType = new DragDropType();
        public DragDrop()
        {
            InitializeComponent();
            this.AllowDrop = true;
            this.DragEnter += FormdragEnter;
            this.DragDrop += FormdragDrop;
        }

        private void FormdragEnter(object snder, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
                e.Effect = DragDropEffects.None;
        }
        private void FormdragDrop(object sender, DragEventArgs e)
        {
            string [] filepath=((string[])e.Data.GetData(DataFormats.FileDrop));
            foreach(string p in filepath)
            {
                Form pa = new Form();
                pa.BackgroundImageLayout = ImageLayout.Zoom;
                pa.BackgroundImage=Image.FromFile(p);

                pa.Show();
                
            }
        }
        private void DragDrop_Load(object sender, EventArgs e)
        {
            // textBox1.AllowDrop = true;
            textBox1.MouseDown += mouseDown;
            //  textBox1.DragDrop += dragDrop;
            //  textBox1.DragEnter += dragEnter;

            textBox2.AllowDrop = true;
            textBox2.MouseDown += mouseDown;
            textBox2.DragEnter += dragEnter;
            textBox2.DragDrop += dragDrop;


            listBox1.AllowDrop = true;


            pictureBox1.MouseDown += picmouseDown;
            pictureBox1.Image=Image.FromFile(@"C:\Users\sakeralfaqih\Documents\man.jpeg");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;

            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.BorderStyle=  BorderStyle.Fixed3D;
            pictureBox2.AllowDrop = true;
            pictureBox2.DragEnter += pitdragEnter;
            pictureBox2.DragDrop += pitdragDrop;

            panel1.AllowDrop = true;
            panel1.DragEnter += pandragEnter;
            panel1.DragDrop += pandragDrop;
        }

        private void mouseDown(object sender, MouseEventArgs e)
        {
            if (!string.IsNullOrEmpty(((TextBox)sender).Text))
            {
                ((TextBox)sender).DoDragDrop(((TextBox)sender).Text, DragDropEffects.Copy);

            }
            //if(e.Button == MouseButtons.Right)
            // {
            //     ((TextBox)sender).DoDragDrop(((TextBox)sender).SelectedText, DragDropEffects.Copy);

            // }


        }
        private void dragEnter(object snder, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
                e.Effect = DragDropEffects.None;
        }
        private void dragDrop(object sender, DragEventArgs e)
        {
            ((TextBox)sender).Text = e.Data.GetData(DataFormats.Text).ToString();
        }

        private void listBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (listBox1.SelectedIndex > -1)
            {
                //DoDragDrop(listBox1.SelectedItem, DragDropEffects.Copy);

                DataObject data = new DataObject();
                data.SetData("su", listBox1);
                data.SetData(DataFormats.Text, listBox1.SelectedItem);
                DoDragDrop(data, DragDropEffects.Copy);
            }


        }

        private void listBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                if (e.Data.GetData("su") != sender)
                {
                    e.Effect = DragDropEffects.Copy;

                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void listBox1_DragDrop(object sender, DragEventArgs e)
        {
            listBox1.Items.Add(e.Data.GetData(DataFormats.Text).ToString());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void picmouseDown(object sender, MouseEventArgs e)
        {
            if (pictureBox1.Image!=null)
            {
                pictureBox1.DoDragDrop(pictureBox1.Image, DragDropEffects.Copy);

            }
        }
        private void pitdragEnter(object snder, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Bitmap))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
                e.Effect = DragDropEffects.None;
        }
        private void pitdragDrop(object sender, DragEventArgs e)
        {
            pictureBox2.Image = ((Bitmap)e.Data.GetData(DataFormats.Bitmap));
        }
        private void pandragEnter(object snder, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
                e.Effect = DragDropEffects.None;
        }
        private void pandragDrop(object sender, DragEventArgs e)
        {
            //TextBox text = new TextBox();
            //text.Multiline = true;
           // MessageBox.Show(((string[])e.Data.GetData(DataFormats.FileDrop))[1]);
             panel1.BackgroundImage =Image.FromFile(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
            ////text.Text =File.ReadAllText(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
            ////text.Size = new Size(panel1.Width - 35, panel1.Height - 20);
            ////panel1.Controls.Add(text);
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
