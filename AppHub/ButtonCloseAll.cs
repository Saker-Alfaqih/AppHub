using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AppHub
{
    public class ButtonCloseAll:Button
    {
        public ButtonCloseAll()
        {
            
            this.Click += (s, e) => { Application.Exit(); };
        }

    }
}
