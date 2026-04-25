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
    public class ReduText:TextBox
    {
        public ReduText()
        {
            this.TextChanged += textChanged;
        }

        
        void textChanged(object sender,EventArgs e)
        {
            if (this.TextLength > 2)
            {
                int n = this.TextLength - 1;
                string s = this.Text;

               
                    if (s[n-2] == ' ' && s[n - 1] == ' ')
                    {
                        s = s.Remove(n - 1, 1);

                    }

                
                this.Text = s;
                this.SelectionStart = s.Length;

            }
            //if (this.TextLength > 2)
            //{ 
            //    int n = this.TextLength - 1;          
            //    string s = this.Text;

            //    for (int i = 0; i < n; i++)
            //    {
            //        if (s[i] == ' ' && s[i + 1] == ' ')
            //        {
            //           s=s.Remove(i+1, 1);

            //        }

            //    } 
            //        this.Text = s;
            //        this.SelectionStart =s.Length;

            //}



        }
    }
}
