using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace AppHub
{
    public class FormQuseOne : Form
    {
        public FormQuseOne()
        {
            this.Size = new Size(300, 300);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, this.Width, this.Height);
                this.Region = new Region(path);
            }
            this.AllowDrop = true;
            this.DragEnter += DragEnter_FormQuseOne;
            this.DragDrop += DragDrop_FormQuseOne;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            //base.OnPaint(e);

            //using (GraphicsPath path = new GraphicsPath())
            //{
            //    path.AddEllipse(0, 0, this.Width, this.Height);
            //    this.Region = new Region(path);
            //}
        }
       
        void DragEnter_FormQuseOne(Object s, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;

            }
        }
        void DragDrop_FormQuseOne(Object s, DragEventArgs e)
        {
            string[] ph = ((string[])e.Data.GetData(DataFormats.FileDrop));
            FormQuseOne_show quseOne_Show = new FormQuseOne_show();
            quseOne_Show.setPhotos(ph);
            quseOne_Show.Show();


        }
    }
        
}
