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
    public partial class CreatUserForm : Form
    {
        User[] user = new User[20];
        public CreatUserForm()
        {
            InitializeComponent();
        }

        private void CreatUserForm_Load(object sender, EventArgs e)
        {
            panel2.Visible = false;         
            label3.Text = "تسجيل الدخول";
        }


        /// ///////////////////////////////////////////////////////
        /// 
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            label3.Text = "انشاء مستخدم";
            panel2.Visible = true;
            panel1.Visible = false;
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool b = true;
            if (textBox2.Text != "")
            {
                if (User.count >= 0)
                {
                    for (int i = 0; i <= User.count; i++)
                    {
                        if (user[i].Name == textBox2.Text)
                        {
                            MessageBox.Show("اسم المستخدم موجود قم بدخل اسم اخر");
                            b = false;
                            break;
                        }
                    }
                }
                if (b == true)
                {
                    if (textBox3.Text == textBox4.Text)
                    {
                        User.count++;
                        user[User.count] = new User();

                        user[User.count].setUser(textBox2.Text, textBox3.Text);
                        if (MessageBox.Show("save") == DialogResult.OK)
                        {
                            panel2.Visible = false;
                            panel1.Visible = true;
                            label3.Text = "تسجيل الدخول";
                            textBox2.Text = "";
                            textBox3.Text = "";
                            textBox4.Text = "";


                        }
                    }
                    if (panel2.Visible == true)
                        MessageBox.Show("تاكيد كلمة المرور خطاء");

                }
                
            }
            else
                MessageBox.Show("name Empty");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (!ISnumber(textBox3.Text))
                textBox3.Text = "";    
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        /// <summary>
    
      
        bool ISstring(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if ((text[i] < 'a' || text[i] > 'z') && (text[i] < 'A' || text[i] > 'Z'))
                    return false;
            }
            return true;

        }
        bool ISnumber(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] <'0' || text[i] >'9') 
                    return false;
            }
            return true;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!ISnumber(textBox1.Text))
                textBox1.Text = "";
           

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (!ISstring(textBox2.Text))
                textBox2.Text = "";
          
           
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (!ISnumber(textBox4.Text))
                textBox4.Text = "";
      
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox5.Text != "" && textBox1.Text != "")
            {
                for (int i = 0; i <= User.count; i++)
                {
                    if (user[i].Name == textBox5.Text)
                    {
                        user_add_studentForm useradd = new user_add_studentForm(user[i]);
                        useradd.Show();
                        this.Hide();
                        break;
                    }
                }


            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (!ISstring(textBox2.Text))
                textBox2.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel1.Visible = true;
        }

        /// ///////////////////////////////////////////////////////
        



    }
}
