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
    public partial class _ٍShowUserstudentForm : Form
    {
        User user;
        public _ٍShowUserstudentForm(User u)
        {
            InitializeComponent();
            user = u;
        }

        private void _ٍShowUserstudentForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i <= user.Scount; i++)
            {
                listBox1.Items.Add(user.std[i].name);
                listBox2.Items.Add(user.std[i].section);
                listBox3.Items.Add(user.std[i].level);
                listBox4.Items.Add(user.std[i].subject);
                listBox5.Items.Add(user.std[i].degree);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.SelectedIndex = listBox2.SelectedIndex = listBox3.SelectedIndex = listBox4.SelectedIndex = listBox5.SelectedIndex = ((ListBox)sender).SelectedIndex;
            if (((ListBox)sender).SelectedIndex != -1)
            {
                pictureBox1.Image = Image.FromFile(user.std[user.Scount].photo);
            }
        }
    }
}
