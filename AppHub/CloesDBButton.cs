using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AppHub
{
    public class CloesDBButton:Button
    {
        public MySqlConnection CloesConnection { set; get; }
        public  CloesDBButton()
        {
            this.Text = "CloesDB";
            this.Size = new Size(120, 40);
            this.BackColor = Color.Red;
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (CloesConnection?.State == ConnectionState.Open)
            {
                if(DialogResult.OK == MessageBox.Show("You are weant close database","woring",MessageBoxButtons.OKCancel))
                   CloesConnection.Close();
            }
        }
    }
}
