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
    public partial class user_add_studentForm : Form
    {
        User user;
        public user_add_studentForm(User u)
        {
            InitializeComponent();
            user = u;
        }

        private void اغلاقToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        bool isform(Form F)
        {
            if (F == null || F.IsDisposed)
            {
                return true;
            }
            return false;

        }

        addstudent add;
        private void اضافةطالبToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //= 
            if (isform(add))
            {
                add = new addstudent(user);
                add.Show();
            }
            else
                add.Show();
        }

        private void user_add_studentForm_Load(object sender, EventArgs e)
        {
            this.Text = user.Name;
        }
        _ٍShowUserstudentForm show;
        private void عرضالطلابToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (isform(show))
            {
                show = new _ٍShowUserstudentForm(user);
                show.Show();
            }
            else
                show.Show();
        }
        update_and_search_ures_student search;
        private void بحثToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (isform(search))
            {
                search = new update_and_search_ures_student(user);
                search.Show();
            }
            else
                search.Show();
        }
        update_and_search_ures_student update;
        private void اغلاقToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            if (isform(update))
            {
                update = new update_and_search_ures_student(user);
                update.update_student();
                update.Show();
            }
            else
            update.Show();
        }
        user_search_all_student searchall;
        private void البحثالكلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isform(searchall))
            {
                searchall = new user_search_all_student(user);
                searchall.Show();
            }
            else
                searchall.Show();
        }
    }
}
