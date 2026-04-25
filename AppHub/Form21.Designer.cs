namespace AppHub
{
    partial class Form21
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button3 = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.reduText1 = new Fahad_Al_Ghubri.ReduText();
            this.buttonCloseChild1 = new Fahad_Al_Ghubri.ButtonCloseChild();
            this.reSizeButton1 = new Fahad_Al_Ghubri.ReSizeButton();
            this.SuspendLayout();
            // 
            // button3
            // 
            this.button3.AutoSize = true;
            this.button3.Location = new System.Drawing.Point(448, 228);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 107);
            this.button3.TabIndex = 1;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            this.button3.Paint += new System.Windows.Forms.PaintEventHandler(this.button3_Paint);
            this.button3.Resize += new System.EventHandler(this.button3_Resize);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(191, 75);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(100, 96);
            this.richTextBox1.TabIndex = 5;
            this.richTextBox1.Text = "";
            // 
            // reduText1
            // 
            this.reduText1.Location = new System.Drawing.Point(606, 191);
            this.reduText1.Name = "reduText1";
            this.reduText1.Size = new System.Drawing.Size(100, 20);
            this.reduText1.TabIndex = 4;
            // 
            // buttonCloseChild1
            // 
            this.buttonCloseChild1.Location = new System.Drawing.Point(525, 125);
            this.buttonCloseChild1.Name = "buttonCloseChild1";
            this.buttonCloseChild1.Size = new System.Drawing.Size(75, 23);
            this.buttonCloseChild1.TabIndex = 3;
            this.buttonCloseChild1.Text = "buttonCloseChild1";
            this.buttonCloseChild1.UseVisualStyleBackColor = true;
            // 
            // reSizeButton1
            // 
            this.reSizeButton1.Location = new System.Drawing.Point(640, 148);
            this.reSizeButton1.Name = "reSizeButton1";
            this.reSizeButton1.Size = new System.Drawing.Size(75, 23);
            this.reSizeButton1.TabIndex = 2;
            this.reSizeButton1.Text = "reSizeButton1";
            this.reSizeButton1.UseVisualStyleBackColor = true;
            this.reSizeButton1.Value = 10;
            // 
            // Form21
            // 
            this.ClientSize = new System.Drawing.Size(727, 480);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.reduText1);
            this.Controls.Add(this.buttonCloseChild1);
            this.Controls.Add(this.reSizeButton1);
            this.Controls.Add(this.button3);
            this.Name = "Form21";
            this.Text = "form21";
            this.Load += new System.EventHandler(this.Form21_Load);
            this.Resize += new System.EventHandler(this.Form21_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
       
       
        private System.Windows.Forms.Button button3;
        private ReSizeButton reSizeButton1;
        private ButtonCloseChild buttonCloseChild1;
        private ReduText reduText1;
        private System.Windows.Forms.RichTextBox richTextBox1;
    }
}