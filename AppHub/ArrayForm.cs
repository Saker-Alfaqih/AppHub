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
    public class ArrayForm:Form
    {

        private NumberTextBox trow, tcolume;
        Button_CreatText_Array CreatText_Array;
        Button Rb;
        ButtonClearAll clearAll;
       public ArrayForm()
        {
            this.Size = new Size(539, 519);
            trow = new NumberTextBox();
            tcolume = new NumberTextBox();
            trow.Location = new Point(10, 400);
            tcolume.Location = new Point(trow.Right+10, 400);

            trow.TextChanged += deleteTextBox;
            tcolume.TextChanged += deleteTextBox;

          //  trow.Enter += deleteTextBox;
          //  tcolume.Enter += deleteTextBox;

            CreatText_Array = new Button_CreatText_Array();
            CreatText_Array.Location = new Point(tcolume.Right + 10, 400);
            CreatText_Array.Click += check;

            Rb = new Button();
            Rb.Location = new Point(CreatText_Array.Right + 10, 400);
            Rb.Text = "Random";
            Rb.Click += Random_Number;

            clearAll = new ButtonClearAll();
            clearAll.Location = new Point(Rb.Right + 10, 400);

            this.Controls.Add(clearAll);
            this.Controls.Add(Rb);
            this.Controls.Add(CreatText_Array);
            this.Controls.Add(trow);
            this.Controls.Add(tcolume);
           
        }

        void check(object s,EventArgs e)
        {
            if(CreatText_Array.Row==0)
            if (trow.Text!=""&& tcolume.Text!="")
            {
                CreatText_Array.Row = int.Parse(trow.Text);
                CreatText_Array.Colume = int.Parse(tcolume.Text);
            }
           
        }

        void Random_Number(object s, EventArgs e) {

            if (trow.Text != "" && tcolume.Text != "")
            {


                Random r = new Random();
                foreach (TextBox t in this.Controls.OfType<TextBox>())
                {
                    if (t != trow && t != tcolume)
                    {
                        t.Text = r.Next(2000,2025).ToString();
                    }
                }
            }
            
        }

        void deleteTextBox(object s, EventArgs e)
        {
         
            for (int i = 0; i < 5; i++)
            {


                foreach (TextBox t in this.Controls.OfType<TextBox>())
                {

                    if (t != trow && t != tcolume)
                    {
                        this.Controls.Remove(t);
                    }
                }
            }
            CreatText_Array.Row = 0;
        }





    }
}
