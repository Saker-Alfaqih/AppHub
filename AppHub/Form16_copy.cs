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
    public partial class Form16_copy : Form
    {
        
        public Form16_copy(TextBox[,] temp)
        {
            InitializeComponent();

            for (int i = 0; i < temp.GetLength(0); i++)
            {
                for (int j = 0; j < temp.GetLength(1); j++)
                {
                    panel1.Controls.Add(temp[i, j]);
                }
            }
        }
    }
}
