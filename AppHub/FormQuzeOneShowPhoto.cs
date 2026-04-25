using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace AppHub
{
    public partial class FormQuzeOneShowPhoto : Form
    {
        public FormQuzeOneShowPhoto(string p)
        {
            InitializeComponent();
            pictureBoxShape1.Image = Image.FromFile(p);
            this.Size = new Size(300, 300);
            this.MouseDown += (s, e) =>
            {
                if(e.Button==MouseButtons.Left)
                this.DoDragDrop(this, DragDropEffects.Move);
            };
        }

        private void FormQuzeOneShowPhoto_Load(object sender, EventArgs e)
        {

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
           

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, this.Width, this.Height);
                this.Region = new Region(path);
            }
        }

        private void FormQuzeOneShowPhoto_Resize(object sender, EventArgs e)
        {
            pictureBoxShape1.Size = this.Size;
        }
    }
}
