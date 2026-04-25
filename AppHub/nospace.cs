using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AppHub
{
    public class nospace:TextBox
    {
        public nospace()
        {
            this.TextChanged += textChanged;
        }
        void textChanged(object sender, EventArgs e)
        {
            int n = this.TextLength - 1;
            string s = this.Text;
            if (this.Text[n - 1] == ' ' && this.Text[n] == ' ')
            {

                this.SelectionStart = n - 1;
            }



        }
    
    }
}
