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
    public class GraphicsForm:Form
    {

        public GraphicsForm()
        {
            this.Size = new Size(790, 519);
           

        }
        int i = 1;
        private void Drawing_Graphice(object s,EventArgs e)
        {

            switch (i)
            {
                case 1:
                    {

                        using (Graphics g = CreateGraphics())
                        {
                            g.DrawEllipse(new Pen(Color.Blue), 320, 150, 100, 100);
                        }

                        i++;

                    }break;
                case 2:
                    {
                        Rectangle rectangle = new Rectangle(new Point(320, 150), new Size(100, 100));
                        using (Graphics g = CreateGraphics())
                        {
                            g.Clear(Color.White);
                            g.DrawRectangle(new Pen(Color.DarkGreen,3), rectangle);
                            g.FillRectangle(Brushes.BlueViolet, rectangle);
                        }


                        i++;
                    }
                    break;
                case 3:
                    {
                        
                        using (Graphics g = CreateGraphics())
                        {
                            g.Clear(Color.White);
                            using(SolidBrush brush = new SolidBrush(Color.Yellow))
                            {
                                g.FillEllipse(brush, 320, 150, 100, 100);

                            }
                            g.DrawEllipse(new Pen(Color.Blue), 320, 150, 100, 100);
                        }


                        i++;
                    }
                    break;

                case 4:
                    {
                        Rectangle rectangle = new Rectangle(new Point(320, 150), new Size(100, 100));

                        using (Graphics g = CreateGraphics())
                        {
                            g.Clear(Color.White);
                            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.Yellow, Color.Green,LinearGradientMode.Vertical))
                            {
                                g.FillRectangle(brush, rectangle);

                            }
                            g.DrawRectangle(new Pen(Color.Black), rectangle);
                        }


                        i++;
                    }
                    break;

                case 5:
                    {

                        Rectangle rectangle = new Rectangle(new Point(320, 150), new Size(100, 100));
                        using(GraphicsPath path =new GraphicsPath())
                        {
                            path.AddRectangle(rectangle);

                            using (Graphics g = CreateGraphics())
                            {
                                g.Clear(Color.White);
                                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.Red, Color.Green, LinearGradientMode.Vertical))
                                {
                                    g.FillPath(brush, path);

                                }
                                g.DrawPath(new Pen(Color.Black), path);
                            }
                        }
                        


                        i++;
                    }
                    break;
                case 6:
                    {

                        GraphicsPath path = new GraphicsPath();
                        path.AddEllipse(320, 150, 100, 100);

                        using (Graphics g = CreateGraphics())
                        {
                            g.Clear(Color.White);
                            using (SolidBrush brush = new SolidBrush(Color.Yellow))
                            {
                                g.FillEllipse(brush, 320, 150, 100, 100);

                            }
                            g.DrawPath(new Pen(Color.Black), path);
                            g.DrawString("circul", new Font(Font.FontFamily,11, FontStyle.Bold), new SolidBrush(Color.Black), 350, 180);
                        }

                        i++;
                    }
                    break;
            }
        }

        
    }
}
