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
    public partial class Form18 : Form
    {
        public Form18()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
         
        }
        MenuStrip menuStrip;
        ToolStripMenuItem open, opens, close,show,vertical,horizontal, Cascade;
        private void Form18_Load(object sender, EventArgs e)
        {
            menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.BurlyWood;
            
            open = new ToolStripMenuItem("open",null,openchiled);
            open.ShortcutKeys = Keys.Control | Keys.O;

            opens = new ToolStripMenuItem("opens", null, openchileds);
            opens.ShortcutKeys = Keys.Control | Keys.C;

            close = new ToolStripMenuItem("close", null, closechileds);
            close.ShortcutKeys = Keys.Control | Keys.X;

            vertical = new ToolStripMenuItem("vertical", null, (s, ee) => { this.LayoutMdi(MdiLayout.TileVertical); });
            vertical.ShortcutKeys = Keys.Control | Keys.V;

            horizontal = new ToolStripMenuItem("horizontal", null, (s, ee) => { this.LayoutMdi(MdiLayout.TileHorizontal); });
            horizontal.ShortcutKeys = Keys.Control | Keys.H;

            Cascade = new ToolStripMenuItem("Cascade", null, (s, ee) => { this.LayoutMdi(MdiLayout.Cascade); });
            Cascade.ShortcutKeys = Keys.Control | Keys.V;

            show = new ToolStripMenuItem("show");
            show.DropDownItems.AddRange(new ToolStripItem[] { open, opens, close });

            menuStrip.Items.Add(show);
            menuStrip.Items.Add(vertical);
            menuStrip.Items.Add(horizontal);
            menuStrip.Items.Add(Cascade);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

        }
        void openchiled(object s,EventArgs e)
        {
            Form f = new Form();
            f.Size = new Size(100, 100);
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
        }
        void openchileds(object s, EventArgs e)
        {
            for (int i = 0; i < 6; i++) 
            { 
                Form f = new Form();
                f.Size = new Size(100, 100);
                f.Text = i.ToString();
                f.MdiParent = this;
                f.Show();
             }
        }
        void closechileds(object s, EventArgs e)
        {
            foreach (Form item in this.MdiChildren)
            {
                item.Close();
            }
        }
    }
}
