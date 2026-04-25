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
    public class ShapeButton:Button
    {
        public enum Buttonshape { squer,circul}
        public Buttonshape Btshape { set; get; } = Buttonshape.squer;
        public ShapeButton()
        {
        
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(100, 100);
        }
        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            GraphicsPath path = new GraphicsPath();
            if (Btshape == Buttonshape.squer)
            {
                path.AddRectangle(new Rectangle(0,0,this.Width,this.Height));
              
                using(LinearGradientBrush brush=new LinearGradientBrush(this.ClientRectangle, Color.DarkSeaGreen, Color.DarkOrange,45F))
                {
                    pevent.Graphics.FillRectangle(brush, new Rectangle(0, 0, this.Width, this.Height));
                };

            }
            else
            {
                
                path.AddEllipse(0,0, this.Width, this.Height);
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.DarkSeaGreen, Color.DarkOrange, 45F))
                {
                    pevent.Graphics.FillEllipse(brush, 0, 0, this.Width, this.Height);
                };
            }
            this.Region = new Region(path);
            StringFormat format = new StringFormat
            {
               Alignment = StringAlignment.Center,
               LineAlignment=StringAlignment.Center
             };

            pevent.Graphics.DrawString(this.Text, this.Font, Brushes.Brown, this.ClientRectangle,format);
            
        }
    }
}
