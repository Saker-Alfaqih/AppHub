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
    public partial class update_and_search_ures_student : Form
    {
        User user;
        public update_and_search_ures_student(User u)
        {
            InitializeComponent();
            user = u;
        }

        private void update_and_search_ures_student_Load(object sender, EventArgs e)
        {
           // Height = groupBox1.Bottom + 20;
        }
        public void update_student()
        {
            groupBox1.Visible = false;
            Height = button1.Bottom + button1.Height+30;
            label1.Text = "تعديل";
            label2.Text = "اسم الطالب المرد تعدبل";
            button1.Text = "تعديل";
            label13.Visible = false;
            pictureBox1.Visible = false;
        }
        

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "بحث")
            {
                for (int i = 0; i <= user.Scount; i++)
                {
                    if (user.std[i].name == textBox2.Text)
                    {
                        label8.Text = user.std[i].name;
                        label9.Text = user.std[i].section;
                        label10.Text = user.std[i].level;
                        label11.Text = user.std[i].subject;
                        label12.Text = user.std[i].degree;
                        pictureBox1.Image = Image.FromFile(user.std[i].photo);
                        break;

                    }

                }
            }
            if (button1.Text == "تعديل")
            {
                for (int i = 0; i <= user.Scount; i++)
                {
                    if (user.std[i].name == textBox2.Text)
                    {
                        addstudent add = new addstudent(user, i);
                        add.update_student(user.std[i].name, user.std[i].section, user.std[i].level, user.std[i].subject, user.std[i].degree, user.std[i].photo);
                        add.Show();
                        break;
                    }
                }
            }
            
        }
    }
}
