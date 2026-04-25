using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AppHub
{
    public class control:Form
    {

        Button n;
      public control()
        {
          //creatanythinks<TextBox>();
           // creatanythinkss<Button>(n);
            creatanythinksss(n);
        }

        public void creatanythinks<T>()where T:Control,new()
        {

            T contro =   new T();
            contro.Text = "hhh";
            this.Controls.Add(contro);



        }
        public void creatanythinkss<T>(Control m) where T : Control, new()
        {

             m = new T();
            m.Text = "hhh";
            this.Controls.Add(m);



        }
        public void creatanythinksss(Control m) 
        {
            Type t = Type.GetType("System.Windows.Forms.Button, System.Windows.Forms");
             m = (Control)Activator.CreateInstance(t);
            m.Text = "hhh";
            this.Controls.Add(m);

        }

    }
}
