using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHub
{
    public class DragDropType
    {
        public DragDropEffects DropEffects;
       public  void DragDrop_MouseDown(Control control)
        {
            control.DoDragDrop(control.Text, DropEffects);
        }
    }
}
