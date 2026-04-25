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
    public class Button_CreatText_Array:Button
    {
        public TextBox[,] ArrayText;
        public int Row { set; get; } = 0;
        public int Colume { set; get; } = 0;
        public int PointX { set; get; } = 10;
        public int PointY { set; get; } = 10;
        public Button_CreatText_Array()
        {
            this.Text = "CreatArray";
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (Row != 0 && Colume != 0)
            {
                int x= PointX, y= PointY;
                ArrayText = new TextBox[Row, Colume];

              
                for (int i = 0; i < Row; i++)
                {
                    int j = 0;
                    for ( j = 0; j < Colume; j++)
                    {
                        ArrayText[i, j] = new TextBox()
                        {
                            Size=new Size(60,40),
                            Location=new Point(x,y)
                        };
                     
                        x += 5 + ArrayText[i, j].Width;
                        this.Parent.Controls.Add(ArrayText[i, j]);
                    }
                    x = PointX;
                   y +=5+ArrayText[i, j-1].Height;
                    
                }

                
            }
            else
            {
                MessageBox.Show("The Row Or Colume Is Impety");
            }

        }



    }
}
