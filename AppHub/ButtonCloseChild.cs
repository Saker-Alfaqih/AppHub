using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AppHub
{
    public class ButtonCloseChild:Button
    {
        public ButtonCloseChild()
        {
            //this.Click += (s, e) =>
            //{
            //    while (Application.OpenForms.Count > 1)
            //    {
            //        Application.OpenForms[Application.OpenForms.Count - 1].Close();
            //    }

            //};
            this.Click += closeAll;
        }
        private void closeAll(object s,EventArgs e)
        {
            foreach(Form f in Application.OpenForms.OfType<Form>())
            {
                if (f != this.Parent)
                    f.Close();
            }
        }
    }
}
