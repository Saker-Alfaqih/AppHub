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
    public partial class user_search_all_student : Form
    {
        User user;
        public user_search_all_student(User u)
        {
            InitializeComponent();
               user=u;
        }

        private void user_search_all_student_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
            listBox5.Items.Clear();
            if (textBox1.Text != "")
            {
                for (int i = 0; i <= user.Scount; i++)
                {
                    int n = user.std[i].name.IndexOf(textBox1.Text, 0, 5);
                    if (n != -1)
                    {
                        listBox1.Items.Add(user.std[i].name);
                        listBox2.Items.Add(user.std[i].section);
                        listBox3.Items.Add(user.std[i].level);
                        listBox4.Items.Add(user.std[i].subject);
                        listBox5.Items.Add(user.std[i].degree);
                    }
                }
            }
        }
    }
}
