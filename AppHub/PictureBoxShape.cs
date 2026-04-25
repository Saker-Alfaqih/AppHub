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
    public class PictureBoxShape:PictureBox
    {
        public enum Shape { circle,rectangle};
        public Shape Shape_Phote { set; get; } = Shape.circle;
        public PictureBoxShape()
        {
            this.Size = new Size(200, 100);
         
            this.SizeMode = PictureBoxSizeMode.Zoom;
            
            
        }
        FormQuseOne_show ss;
        public PictureBoxShape(FormQuseOne_show s)
        {
            this.Size = new Size(200, 100);

            this.SizeMode = PictureBoxSizeMode.Zoom;
            this.DragEnter += DragEnterpicture;
            this.DragDrop += DragDroppicture;
            this.AllowDrop = true;
            ss = s;
         
        }
            void DragEnterpicture(object s,DragEventArgs e)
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
        void DragDroppicture(object s, DragEventArgs e)
        {

            string[] p = ((string[])e.Data.GetData(DataFormats.FileDrop));
            ss.setPhotos(p);
       

        }
        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
            GraphicsPath path = new GraphicsPath();
            if (Shape_Phote == Shape.circle)
            {
                path.AddEllipse(0, 0, this.Width, this.Height);
            }
            else
            {
                path.AddRectangle(new Rectangle(0, 0, this.Width, this.Height));
            }

            this.Region = new Region(path);

        }
        void drawing()
        {
            GraphicsPath path = new GraphicsPath();
            if (Shape_Phote == Shape.circle)
            {
                path.AddEllipse(0, 0, this.Width, this.Height);
            }
            else
            {
                path.AddRectangle(new Rectangle(0, 0, this.Width, this.Height));
            }

            this.Region = new Region(path);
        }
    }
}
