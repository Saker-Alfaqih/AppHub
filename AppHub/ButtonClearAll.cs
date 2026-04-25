using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AppHub
{
    public class ButtonClearAll:Button
    {
        public ButtonClearAll()
        {
            this.Text = "ClearAll";
            this.Click += (s,e)=> { clear(this.Parent); };



        }
       
        void clear(Control control)
        {
                foreach (Control item in control.Controls)
                {
                if (item.HasChildren)
                    clear(item);

                else if (item is TextBox)
                    ((TextBox)item).Clear();


                }
            
        }
    }
}
