using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
namespace AppHub
{
    public class ButtonLightColor : Button
    {
        private Timer timer = new Timer();
        private Random r = new Random();
        public enum Opration
        {
            Leght,
            Dark
        }
        private Opration leghtdark= Opration.Dark;
        public Opration LeghtDark
        {
            set
            {
                leghtdark = value;
            }
            get
            {
                return leghtdark;
            }
        }

        //private bool leght;
        //public bool Leght
        //{
        //    set
        //    {
        //        leght = value;
        //        timer.Enabled = true;
        //    }
        //    get
        //    {
        //        return leght;
        //    }
        //}

        public ButtonLightColor()
        {
            this.Width = 90;
            this.Height = 50;
            this.FlatStyle = FlatStyle.Flat;
            timer.Interval = 300;
           timer.Tick += (s, e) => this.BackColor = Colorstyle();
           timer.Enabled = false;
            this.Click += (s, e) =>
            {
                if (timer.Enabled == true)
                {
                    timer.Stop();
                }
               else if (this.LeghtDark == Opration.Leght)
                {
                    timer.Start();
                }
                else
                {
                    timer.Stop();
                }

               
            };


        }
        private Color Colorstyle()
        {
            return Color.FromArgb(r.Next(256), r.Next(256), r.Next(256));
        }
    }

    
}
