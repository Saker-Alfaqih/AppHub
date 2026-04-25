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
    public partial class addstudent : Form
    {
        User user;
        public addstudent(User u)
        {
            InitializeComponent();
            user = u;
        }
        int c=0;
        public addstudent(User u ,int i)
        {
            InitializeComponent();
            user = u;
            c = 0;
        }
      

        private void addstudent_Load(object sender, EventArgs e)
        {
            this.Text = user.Name;
            comboBox1.Items.Add("تقنية معلومات");
            comboBox1.Items.Add("طب بشري");
            comboBox1.Items.Add("طب اسنان");
            comboBox2.Items.Add("المستوى الاول");
            comboBox2.Items.Add("المستوى الثاني");
            comboBox2.Items.Add("المستوى الثالث");

        }

        OpenFileDialog file = new OpenFileDialog();
        private void button3_Click(object sender, EventArgs e)
        {
            
            file.Filter = "Image File (.*jpg)|*.png";
            if (file.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(file.FileName);

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (comboBox1.Text == "تقنية معلومات")
                {
                    comboBox3.Items.Clear();
                    comboBox3.Text = "";
                    comboBox3.Items.Add("رياضيات");
                    comboBox3.Items.Add("انجليزي");
                    comboBox3.Items.Add("برمجه");
                }
            else if (comboBox1.Text == "طب بشري")
                {
                    comboBox3.Items.Clear();
                    comboBox3.Text = "";
                    comboBox3.Items.Add("تشريح");
                    comboBox3.Items.Add("انجليزي");
                }
            else if (comboBox1.Text == "طب اسنان")
                {
                    comboBox3.Items.Clear();
                    comboBox3.Text = "";
                    comboBox3.Items.Add("تقويم");
                    comboBox3.Items.Add("انجليزي");

                }
            
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //bool f=true;
            //foreach (Control c in this.Controls)
            //{
            //    if (c.Text == "")
            //        f = false;              
            //}
            if (button1.Text == "اضافه")
            {
                if (MessageBox.Show("save") == DialogResult.OK)
                {
                    user.Scount++;
                    user.std[user.Scount] = new students();
                    user.std[user.Scount].setstudent(textBox2.Text, comboBox1.SelectedItem.ToString(), comboBox2.SelectedItem.ToString(), comboBox3.SelectedItem.ToString(), textBox1.Text, file.FileName);
                    this.Close();
                }
            }
            else
            {
                if (MessageBox.Show("update") == DialogResult.OK)
                {

                    user.std[c].setstudent(textBox2.Text, comboBox1.Text, comboBox2.Text, comboBox3.Text, textBox1.Text, file.FileName);
                    this.Close();
                }
            }
            
        }
        public void update_student(string n, string s, string l, string oj, string d, string p)
        {
            button1.Text = "تعديل";
            textBox2.Text = n;
          
            
            comboBox1.Text = s;
          //  comboBox1.SelectedItem = s;
            comboBox2.Text = l;
           // comboBox2.SelectedItem = l;
            comboBox1_SelectedIndexChanged(comboBox1, null);
             comboBox3.Text = oj;
           // comboBox3.SelectedItem = oj;
            textBox1.Text = d;
           
            pictureBox1.Image = Image.FromFile(p);
            file.Filter = "Image File (.*jpg)|*.png";
            file.FileName = p;



        }
    }
}
