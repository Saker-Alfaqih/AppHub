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
    public partial class FormQuze : Form
    {
        public FormQuze()
        {
            InitializeComponent();
        }

        MenuStrip menuStrip;
        ToolStripMenuItem q1;

        private void FormQuze_Load(object sender, EventArgs e)
        {
            this.DragEnter += DragEnterform;
            this.DragDrop += DragDropform;
            this.AllowDrop = true;
          
            this.IsMdiContainer = true;
            menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.YellowGreen;

            q1=new  ToolStripMenuItem("Q1",null,quzeone);
            q1.BackColor = Color.WhiteSmoke;
            menuStrip.Items.Add(q1);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

        }
        
         
        
    void DragEnterform(object s, DragEventArgs e)
    {
           
        if (e.Data.GetDataPresent(typeof(FormQuzeOneShowPhoto)))
        {
            e.Effect = DragDropEffects.Move;
        }
        else
        {
            e.Effect = DragDropEffects.None;

        }
    }
    void DragDropform(object s, DragEventArgs e)
    {

            FormQuzeOneShowPhoto p = ((FormQuzeOneShowPhoto)e.Data.GetData(typeof(FormQuzeOneShowPhoto)));
            p.MdiParent = this;
            p.Location = new Point(e.X-p.Left, e.Y - p.Top);
      


    }
    void quzeone(object sender, EventArgs e)
        {
            FormQuseOne one = new FormQuseOne();
            one.StartPosition = FormStartPosition.CenterScreen;
            one.MdiParent = this;
            one.Show();
        }
    }
}
