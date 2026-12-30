using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using VCardix.Properties;
namespace VCardix
{
    partial class VCardixAdressWindow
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
            this.TLPBtn = new TableLayoutPanel();
            this.BtnSave = new TSCustomButton();
            this.BtnCancel = new TSCustomButton();
            this.lblPobox = new Label();
            this.txtPOBox = new TextBox();
            this.txtRegion = new TextBox();
            this.lblCountry = new Label();
            this.txtPostal = new TextBox();
            this.lblPoCode = new Label();
            this.lblRegion = new Label();
            this.txtCountry = new TextBox();
            this.txtCity = new TextBox();
            this.lblCity = new Label();
            this.txtStreet = new TextBox();
            this.lblApartment = new Label();
            this.lblStreet = new Label();
            this.txtApartment = new TextBox();
            this.BackPanel.SuspendLayout();
            this.TLPBtn.SuspendLayout();
            this.SuspendLayout();
            // 
            // BackPanel
            // 
            this.BackPanel.Controls.Add(this.TLPBtn);
            this.BackPanel.Controls.Add(this.lblPobox);
            this.BackPanel.Controls.Add(this.txtPOBox);
            this.BackPanel.Controls.Add(this.txtRegion);
            this.BackPanel.Controls.Add(this.lblCountry);
            this.BackPanel.Controls.Add(this.txtPostal);
            this.BackPanel.Controls.Add(this.lblPoCode);
            this.BackPanel.Controls.Add(this.lblRegion);
            this.BackPanel.Controls.Add(this.txtCountry);
            this.BackPanel.Controls.Add(this.txtCity);
            this.BackPanel.Controls.Add(this.lblCity);
            this.BackPanel.Controls.Add(this.txtStreet);
            this.BackPanel.Controls.Add(this.lblApartment);
            this.BackPanel.Controls.Add(this.lblStreet);
            this.BackPanel.Controls.Add(this.txtApartment);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 0);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(10);
            this.BackPanel.Size = new Size(684, 301);
            this.BackPanel.TabIndex = 0;
            // 
            // TLPBtn
            // 
            this.TLPBtn.AutoSize = true;
            this.TLPBtn.ColumnCount = 2;
            this.TLPBtn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.TLPBtn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.TLPBtn.Controls.Add(this.BtnSave, 0, 0);
            this.TLPBtn.Controls.Add(this.BtnCancel, 1, 0);
            this.TLPBtn.Dock = DockStyle.Bottom;
            this.TLPBtn.Location = new Point(10, 256);
            this.TLPBtn.Name = "TLPBtn";
            this.TLPBtn.RowCount = 1;
            this.TLPBtn.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.TLPBtn.Size = new Size(664, 35);
            this.TLPBtn.TabIndex = 14;
            // 
            // BtnSave
            // 
            this.BtnSave.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnSave.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnSave.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnSave.BorderRadius = 10;
            this.BtnSave.BorderSize = 0;
            this.BtnSave.Cursor = Cursors.Hand;
            this.BtnSave.Dock = DockStyle.Fill;
            this.BtnSave.FlatAppearance.BorderSize = 0;
            this.BtnSave.FlatStyle = FlatStyle.Flat;
            this.BtnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnSave.ForeColor = Color.White;
            this.BtnSave.Location = new Point(3, 0);
            this.BtnSave.Margin = new Padding(3, 0, 3, 0);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Padding = new Padding(5, 0, 5, 0);
            this.BtnSave.Size = new Size(326, 35);
            this.BtnSave.TabIndex = 0;
            this.BtnSave.Text = "KAYDET";
            this.BtnSave.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnSave.TextColor = Color.White;
            this.BtnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSave.UseVisualStyleBackColor = false;
            this.BtnSave.Click += new EventHandler(this.BtnSave_Click);
            // 
            // BtnCancel
            // 
            this.BtnCancel.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnCancel.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnCancel.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnCancel.BorderRadius = 10;
            this.BtnCancel.BorderSize = 0;
            this.BtnCancel.Cursor = Cursors.Hand;
            this.BtnCancel.Dock = DockStyle.Fill;
            this.BtnCancel.FlatAppearance.BorderSize = 0;
            this.BtnCancel.FlatStyle = FlatStyle.Flat;
            this.BtnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnCancel.ForeColor = Color.White;
            this.BtnCancel.Location = new Point(335, 0);
            this.BtnCancel.Margin = new Padding(3, 0, 3, 0);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Padding = new Padding(5, 0, 5, 0);
            this.BtnCancel.Size = new Size(326, 35);
            this.BtnCancel.TabIndex = 1;
            this.BtnCancel.Text = "İPTAL";
            this.BtnCancel.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnCancel.TextColor = Color.White;
            this.BtnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnCancel.UseVisualStyleBackColor = false;
            this.BtnCancel.Click += new EventHandler(this.BtnCancel_Click);
            // 
            // lblPobox
            // 
            this.lblPobox.AutoSize = true;
            this.lblPobox.BackColor = Color.Transparent;
            this.lblPobox.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblPobox.ImeMode = ImeMode.NoControl;
            this.lblPobox.Location = new Point(11, 16);
            this.lblPobox.Margin = new Padding(0, 0, 3, 0);
            this.lblPobox.Name = "lblPobox";
            this.lblPobox.Size = new Size(94, 19);
            this.lblPobox.TabIndex = 0;
            this.lblPobox.Text = "Posta Kutusu:";
            // 
            // txtPOBox
            // 
            this.txtPOBox.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtPOBox.BackColor = SystemColors.Control;
            this.txtPOBox.BorderStyle = BorderStyle.FixedSingle;
            this.txtPOBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtPOBox.Location = new Point(311, 13);
            this.txtPOBox.Name = "txtPOBox";
            this.txtPOBox.Size = new Size(360, 25);
            this.txtPOBox.TabIndex = 1;
            // 
            // txtRegion
            // 
            this.txtRegion.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtRegion.BackColor = SystemColors.Control;
            this.txtRegion.BorderStyle = BorderStyle.FixedSingle;
            this.txtRegion.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtRegion.Location = new Point(311, 137);
            this.txtRegion.Name = "txtRegion";
            this.txtRegion.Size = new Size(360, 25);
            this.txtRegion.TabIndex = 9;
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.BackColor = Color.Transparent;
            this.lblCountry.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblCountry.ImeMode = ImeMode.NoControl;
            this.lblCountry.Location = new Point(11, 202);
            this.lblCountry.Margin = new Padding(0, 0, 3, 0);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new Size(40, 19);
            this.lblCountry.TabIndex = 12;
            this.lblCountry.Text = "Ülke:";
            // 
            // txtPostal
            // 
            this.txtPostal.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtPostal.BackColor = SystemColors.Control;
            this.txtPostal.BorderStyle = BorderStyle.FixedSingle;
            this.txtPostal.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtPostal.Location = new Point(311, 168);
            this.txtPostal.Name = "txtPostal";
            this.txtPostal.Size = new Size(360, 25);
            this.txtPostal.TabIndex = 11;
            // 
            // lblPoCode
            // 
            this.lblPoCode.AutoSize = true;
            this.lblPoCode.BackColor = Color.Transparent;
            this.lblPoCode.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblPoCode.ImeMode = ImeMode.NoControl;
            this.lblPoCode.Location = new Point(11, 171);
            this.lblPoCode.Margin = new Padding(0, 0, 3, 0);
            this.lblPoCode.Name = "lblPoCode";
            this.lblPoCode.Size = new Size(83, 19);
            this.lblPoCode.TabIndex = 10;
            this.lblPoCode.Text = "Posta Kodu:";
            // 
            // lblRegion
            // 
            this.lblRegion.AutoSize = true;
            this.lblRegion.BackColor = Color.Transparent;
            this.lblRegion.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblRegion.ImeMode = ImeMode.NoControl;
            this.lblRegion.Location = new Point(11, 140);
            this.lblRegion.Margin = new Padding(0, 0, 3, 0);
            this.lblRegion.Name = "lblRegion";
            this.lblRegion.Size = new Size(104, 19);
            this.lblRegion.TabIndex = 8;
            this.lblRegion.Text = "Bölge/Eyalet/İl:";
            // 
            // txtCountry
            // 
            this.txtCountry.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtCountry.BackColor = SystemColors.Control;
            this.txtCountry.BorderStyle = BorderStyle.FixedSingle;
            this.txtCountry.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtCountry.Location = new Point(311, 199);
            this.txtCountry.Margin = new Padding(3, 3, 3, 10);
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new Size(360, 25);
            this.txtCountry.TabIndex = 13;
            // 
            // txtCity
            // 
            this.txtCity.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtCity.BackColor = SystemColors.Control;
            this.txtCity.BorderStyle = BorderStyle.FixedSingle;
            this.txtCity.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtCity.Location = new Point(311, 106);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new Size(360, 25);
            this.txtCity.TabIndex = 7;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.BackColor = Color.Transparent;
            this.lblCity.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblCity.ImeMode = ImeMode.NoControl;
            this.lblCity.Location = new Point(11, 109);
            this.lblCity.Margin = new Padding(0, 0, 3, 0);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new Size(45, 19);
            this.lblCity.TabIndex = 6;
            this.lblCity.Text = "Şehir:";
            // 
            // txtStreet
            // 
            this.txtStreet.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtStreet.BackColor = SystemColors.Control;
            this.txtStreet.BorderStyle = BorderStyle.FixedSingle;
            this.txtStreet.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtStreet.Location = new Point(311, 75);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new Size(360, 25);
            this.txtStreet.TabIndex = 5;
            // 
            // lblApartment
            // 
            this.lblApartment.AutoSize = true;
            this.lblApartment.BackColor = Color.Transparent;
            this.lblApartment.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblApartment.ImeMode = ImeMode.NoControl;
            this.lblApartment.Location = new Point(11, 47);
            this.lblApartment.Margin = new Padding(0, 0, 3, 0);
            this.lblApartment.Name = "lblApartment";
            this.lblApartment.Size = new Size(154, 19);
            this.lblApartment.TabIndex = 2;
            this.lblApartment.Text = "Apartman/Daire Bilgisi:";
            // 
            // lblStreet
            // 
            this.lblStreet.AutoSize = true;
            this.lblStreet.BackColor = Color.Transparent;
            this.lblStreet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblStreet.ImeMode = ImeMode.NoControl;
            this.lblStreet.Location = new Point(11, 78);
            this.lblStreet.Margin = new Padding(0, 0, 3, 0);
            this.lblStreet.Name = "lblStreet";
            this.lblStreet.Size = new Size(148, 19);
            this.lblStreet.TabIndex = 4;
            this.lblStreet.Text = "Mahalle/Sokak Adresi:";
            // 
            // txtApartment
            // 
            this.txtApartment.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.txtApartment.BackColor = SystemColors.Control;
            this.txtApartment.BorderStyle = BorderStyle.FixedSingle;
            this.txtApartment.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.txtApartment.Location = new Point(311, 44);
            this.txtApartment.Name = "txtApartment";
            this.txtApartment.Size = new Size(360, 25);
            this.txtApartment.TabIndex = 3;
            // 
            // VCardixAdressWindow
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(684, 301);
            this.Controls.Add(this.BackPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Icon = Resources.VCardixLogo;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VCardixAdressWindow";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VCardixAdressWindow";
            this.Load += new EventHandler(this.VCardixAdressWindow_Load);
            this.BackPanel.ResumeLayout(false);
            this.BackPanel.PerformLayout();
            this.TLPBtn.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel BackPanel;
        private TextBox txtRegion;
        internal Label lblCountry;
        private TextBox txtPostal;
        internal Label lblPoCode;
        internal Label lblRegion;
        private TextBox txtCountry;
        private TextBox txtCity;
        internal Label lblCity;
        private TextBox txtStreet;
        internal Label lblApartment;
        internal Label lblStreet;
        private TextBox txtApartment;
        private TSCustomButton BtnSave;
        private TSCustomButton BtnCancel;
        internal Label lblPobox;
        private TextBox txtPOBox;
        private TableLayoutPanel TLPBtn;
    }
}