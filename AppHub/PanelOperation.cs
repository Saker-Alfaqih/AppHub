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
    public class PanelOperation:Panel
    {
        public TextBox tbone, tbtwo, tbResult;
        public Button btResult,btclear;
        public Label lpone, lptwo, lpResult, lpopertion, lpequl;
        public string Opreation {
            get { return lpopertion.Text; }
            set { lpopertion.Text = value; }
        } 
        public PanelOperation()
        {
            strat();
        }  
        private void strat()
        {
            this.Name = "PanelOperation";
            this.Size = new Size(430, 200);
            this.BackColor = Color.AntiqueWhite;




            lpone = new Label();
            lptwo = new Label();
            lpResult = new Label();
            lpopertion = new Label();
            lpequl = new Label();

            tbone = new TextBox();
            tbtwo = new TextBox();
            tbResult = new TextBox();

            btResult = new Button();
            btclear = new Button();


            //////////////////label////////////////////////
            lpone.Text = "العدد الاول";
            lpone.Location = new Point(340, 30);
            lpone.Font = new Font(Font.FontFamily, 11, FontStyle.Italic);

            lpopertion.Location = new Point(285, 72);
            lpopertion.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
            lpopertion.ForeColor = Color.Black;
            lpopertion.AutoSize = true;
            lpopertion.Text = "+";

            lptwo.Text = "العدد الثاني";
            lptwo.Location = new Point(180, 30);
            lptwo.Font = new Font(Font.FontFamily, 11, FontStyle.Italic);

            lpequl.Text = "=";
            lpequl.Location = new Point(130, 72);
            lpequl.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
            lpequl.ForeColor = Color.Black;
            lpequl.AutoSize = true;


            lpResult.Text = "الناتج";
            lpResult.Location = new Point(50, 30);
            lpResult.Font = new Font(Font.FontFamily, 11, FontStyle.Italic);

            //////////////////////textBox///////////////////
            tbone.Location = new Point(315, 70);
            tbone.KeyPress += tbone_KeyPress;

            tbtwo.Location = new Point(170, 70);
            tbtwo.KeyPress += tbone_KeyPress;

            tbResult.Location = new Point(10, 70);
            tbResult.ReadOnly = true;

            btResult.Location = new Point(315, 130);
            btResult.Size = new Size(94, 35);
            btResult.Text = "حساب";
            btResult.BackColor = Color.Green;
            btResult.Click += btResult_click;

            btclear.Location = new Point(30, 130);
            btclear.Size = new Size(94, 35);
            btclear.Text = "clear";
            btclear.BackColor = Color.Green;
            btclear.Click += btclear_click;

            this.Controls.Add(lpone);
            this.Controls.Add(lpopertion);
            this.Controls.Add(lptwo);
            this.Controls.Add(lpResult);
            this.Controls.Add(lpequl);

            this.Controls.Add(tbone);
            this.Controls.Add(tbtwo);
            this.Controls.Add(tbResult);

            this.Controls.Add(btResult);
            this.Controls.Add(btclear);


        }
        void btResult_click(object s, EventArgs e)
        {

            if (tbone.Text.Trim() != "")
                if (tbtwo.Text.Trim() != "")
                {
                    switch (lpopertion.Text)
                    {
                        case "+": tbResult.Text = (Convert.ToInt32(tbone.Text) + Convert.ToInt32(tbtwo.Text)).ToString(); break;
                        case "-": tbResult.Text = (Convert.ToInt32(tbone.Text) - Convert.ToInt32(tbtwo.Text)).ToString(); break;
                        case "*": tbResult.Text = (Convert.ToInt32(tbone.Text) * Convert.ToInt32(tbtwo.Text)).ToString(); break;
                        case "/": tbResult.Text = (Convert.ToInt32(tbone.Text) / Convert.ToInt32(tbtwo.Text)).ToString(); break;
                    }
                }
                else
                    MessageBox.Show("العدد الثاني فاضي");
            else
                MessageBox.Show("العدد الاول فاضي");
        }

        void btclear_click(object s, EventArgs e)
        {
            tbone.Text = tbtwo.Text = tbResult.Text =null;
        }


        void tbone_KeyPress(object s, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 57) && (e.KeyChar != 8))
                e.Handled = true;
            else
                e.Handled = false;

        }

       
    }

}
