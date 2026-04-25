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
    public class CircularButton:Button
    {
        public CircularButton()
        {
            this.Size = new Size(100, 100);
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
        }
        protected override void OnPaint(PaintEventArgs pevent)
        {

            base.OnPaint(pevent);
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(path);

            using(LinearGradientBrush brush=new LinearGradientBrush(this.ClientRectangle, Color.Yellow, Color.YellowGreen,45F))
            {
                pevent.Graphics.FillEllipse(brush, 0, 0, this.Width, this.Height);

            }

            StringFormat format = new StringFormat
            {
                Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center,
            };
            pevent.Graphics.DrawString(this.Text, this.Font, new SolidBrush(this.ForeColor),this.ClientRectangle,format);



        }
    }
}
