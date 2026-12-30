using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using VCardix.Properties;
namespace VCardix
{
    partial class VCardixImagePreview
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            this.BackPanel = new Panel();
            this.panel1 = new Panel();
            this.ImgPreview = new PictureBox();
            this.BtnSaveImg = new TSCustomButton();
            this.BackPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            ((ISupportInitialize)(this.ImgPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // BackPanel
            // 
            this.BackPanel.Controls.Add(this.panel1);
            this.BackPanel.Controls.Add(this.BtnSaveImg);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 0);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(10);
            this.BackPanel.Size = new Size(434, 261);
            this.BackPanel.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ImgPreview);
            this.panel1.Dock = DockStyle.Fill;
            this.panel1.Location = new Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new Padding(0, 0, 0, 10);
            this.panel1.Size = new Size(414, 206);
            this.panel1.TabIndex = 0;
            // 
            // ImgPreview
            // 
            this.ImgPreview.Dock = DockStyle.Fill;
            this.ImgPreview.Location = new Point(0, 0);
            this.ImgPreview.Name = "ImgPreview";
            this.ImgPreview.Size = new Size(414, 196);
            this.ImgPreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.ImgPreview.TabIndex = 0;
            this.ImgPreview.TabStop = false;
            // 
            // BtnSaveImg
            // 
            this.BtnSaveImg.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnSaveImg.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnSaveImg.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnSaveImg.BorderRadius = 10;
            this.BtnSaveImg.BorderSize = 0;
            this.BtnSaveImg.Cursor = Cursors.Hand;
            this.BtnSaveImg.Dock = DockStyle.Bottom;
            this.BtnSaveImg.FlatAppearance.BorderSize = 0;
            this.BtnSaveImg.FlatStyle = FlatStyle.Flat;
            this.BtnSaveImg.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnSaveImg.ForeColor = Color.White;
            this.BtnSaveImg.Location = new Point(10, 216);
            this.BtnSaveImg.Name = "BtnSaveImg";
            this.BtnSaveImg.Padding = new Padding(5, 0, 5, 0);
            this.BtnSaveImg.Size = new Size(414, 35);
            this.BtnSaveImg.TabIndex = 1;
            this.BtnSaveImg.Text = "Kaydet";
            this.BtnSaveImg.TextColor = Color.White;
            this.BtnSaveImg.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSaveImg.UseVisualStyleBackColor = false;
            this.BtnSaveImg.Click += new EventHandler(this.BtnSaveImg_Click);
            // 
            // VCardixImagePreview
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(434, 261);
            this.Controls.Add(this.BackPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.VCardixLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VCardixImagePreview";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VCardixImagePreview";
            this.FormClosing += new FormClosingEventHandler(this.VCardixImagePreview_FormClosing);
            this.Load += new EventHandler(this.VCardixImagePreview_Load);
            this.BackPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((ISupportInitialize)(this.ImgPreview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel BackPanel;
        private PictureBox ImgPreview;
        private TSCustomButton BtnSaveImg;
        private Panel panel1;
    }
}