using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Text.RegularExpressions;

namespace AppHub
{
    public class TextBoxIFULA:TextBox
    {
       public enum Types { Integer,Float,UpperCase,LouerCase,Arabic}

        Types type;

        public Types Type
        {
            get { return type; }
            set { type = value; }
        }

        public TextBoxIFULA()
        {
            this.KeyPress += TextBoxIFULA_Keypress;
        }
        void TextBoxIFULA_Keypress(object sendr,KeyPressEventArgs e)
        {
            if (this.Type == Types.Integer)
            {
                if ((e.KeyChar < '0' || e.KeyChar > '9' )&& e.KeyChar != 8)
                {
                    e.Handled = true;
                }
            }
            else if(this.Type == Types.Float)
            {
                if ((e.KeyChar < '0' || e.KeyChar > '9') && ( e.KeyChar != 8 && e.KeyChar!='.'))
                {
                    e.Handled = true;
                }
            }
            else if (this.Type == Types.UpperCase)
            {
                if ((e.KeyChar < 'A' || e.KeyChar > 'Z') && e.KeyChar != 8)
                {
                    e.Handled = true;
                }
            }
            else if (this.Type == Types.LouerCase)
            {
                if ((e.KeyChar < 'a' || e.KeyChar > 'z') && e.KeyChar != 8)
                {
                    e.Handled = true;
                }
            }
            else if (this.Type == Types.Arabic)
            {
                if ((e.KeyChar < '\u0600' || e.KeyChar > '\u06FF') && !char.IsControl(e.KeyChar))
               // if (!ContainsArabic(e.KeyChar.ToString()))
                {
                    e.Handled = true;
                }
            }
        }
        bool ContainsArabic(string text)
        {
          
            Regex regex = new Regex(@"[\u0600-\u06FF]");
            return regex.IsMatch(text);
        }
       
    }
}

   

   

