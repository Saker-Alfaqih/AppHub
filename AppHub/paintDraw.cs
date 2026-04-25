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
    public class paintDraw:UserControl
    {
        public enum TypeShap { circul,rectangle}
        public TypeShap typeShap { set; get; } = TypeShap.rectangle;

        public paintDraw()
        {
            this.Paint += paintdraw;
            this.Resize += rsize;
        }
        void rsize(object s, EventArgs e)
        {
            this.Invalidate();
        }
        private void paintdraw(object s,PaintEventArgs e)
        {
            if (typeShap == TypeShap.rectangle)
            {
                e.Graphics.DrawRectangle(new Pen(Color.Gray, 2), 0, 0, this.Width, this.Height);
                e.Graphics.FillRectangle(new SolidBrush(Color.Yellow), 0, 0, this.Width, this.Height);
            }
            else
            {
                e.Graphics.DrawEllipse(new Pen(Color.Gray, 2), 0, 0, this.Width, this.Height);
                e.Graphics.FillEllipse(new SolidBrush(Color.Yellow), 0, 0, this.Width, this.Height);
            }
        }
    }
}
