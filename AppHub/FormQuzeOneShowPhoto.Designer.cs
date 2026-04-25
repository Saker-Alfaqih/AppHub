namespace AppHub
{
    partial class FormQuzeOneShowPhoto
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
            this.pictureBoxShape1 = new Fahad_Al_Ghubri.PictureBoxShape();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShape1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxShape1
            // 
            this.pictureBoxShape1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxShape1.Location = new System.Drawing.Point(4, 0);
            this.pictureBoxShape1.Name = "pictureBoxShape1";
            this.pictureBoxShape1.Shape_Phote = Fahad_Al_Ghubri.PictureBoxShape.Shape.circle;
            this.pictureBoxShape1.Size = new System.Drawing.Size(324, 450);
            this.pictureBoxShape1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxShape1.TabIndex = 0;
            this.pictureBoxShape1.TabStop = false;
            // 
            // FormQuzeOneShowPhoto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(328, 450);
            this.Controls.Add(this.pictureBoxShape1);
            this.Name = "FormQuzeOneShowPhoto";
            this.Text = "FormQuzeOneShowPhoto";
            this.Load += new System.EventHandler(this.FormQuzeOneShowPhoto_Load);
            this.Resize += new System.EventHandler(this.FormQuzeOneShowPhoto_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxShape1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private PictureBoxShape pictureBoxShape1;
    }
}