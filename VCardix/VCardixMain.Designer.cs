using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using VCardix.Properties;
namespace VCardix
{
    partial class VCardixMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            this.BackPanel = new Panel();
            this.BottomInfoLabel = new TSCustomLabel();
            this.BtnAdd = new TSCustomButton();
            this.BtnDelete = new TSCustomButton();
            this.BtnUpdate = new TSCustomButton();
            this.ContactList = new TSCustomListBox();
            this.UIPanel = new TSCustomPanel();
            this.BtnOpenAdressWindow = new TSCustomButton();
            this.dateTimePickerBirthday = new TSCustomDateTimePicker();
            this.ContactUserImage = new PictureBox();
            this.lblFirstName = new Label();
            this.lblMiddleName = new Label();
            this.lblProfileImage = new Label();
            this.lblLastName = new Label();
            this.lblNote = new Label();
            this.lblBirthday = new Label();
            this.textBoxAddress = new TextBox();
            this.lblWebsite = new Label();
            this.lblPhoneCell = new Label();
            this.textBoxOrganization = new TextBox();
            this.lblOrganization = new Label();
            this.lblPhoneHome = new Label();
            this.textBoxNote = new TextBox();
            this.lblAdress = new Label();
            this.textBoxWebsite = new TextBox();
            this.lblPhoneWork = new Label();
            this.textBoxEmail3 = new TextBox();
            this.lblMail3 = new Label();
            this.textBoxFirstName = new TextBox();
            this.textBoxEmail2 = new TextBox();
            this.lblMail1 = new Label();
            this.textBoxMiddleName = new TextBox();
            this.lblMail2 = new Label();
            this.textBoxLastName = new TextBox();
            this.textBoxPhoneWork = new TextBox();
            this.textBoxPhoneHome = new TextBox();
            this.textBoxPhoneMobile = new TextBox();
            this.textBoxEmail1 = new TextBox();
            this.lblSearch = new Label();
            this.textBoxSearch = new TextBox();
            this.HeaderMenu = new MenuStrip();
            this.fileToolStripMenuItem = new ToolStripMenuItem();
            this.importFileToolStripMenuItem = new ToolStripMenuItem();
            this.exportFileToolStripMenuItem = new ToolStripMenuItem();
            this.vCardVersionToolStripMenuItem = new ToolStripMenuItem();
            this.vcard21ToolStripMenuItem = new ToolStripMenuItem();
            this.vcard30ToolStripMenuItem = new ToolStripMenuItem();
            this.vcard40ToolStripMenuItem = new ToolStripMenuItem();
            this.sortingModeToolStripMenuItem = new ToolStripMenuItem();
            this.sortingFullNameToolStripMenuItem = new ToolStripMenuItem();
            this.sortingFirstNameToolStripMenuItem = new ToolStripMenuItem();
            this.sortingLastNameToolStripMenuItem = new ToolStripMenuItem();
            this.sortingPhoneToolStripMenuItem = new ToolStripMenuItem();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.MainToolTip = new ToolTip(this.components);
            this.CXImageMenu = new ContextMenuStrip(this.components);
            this.cxImageSelectToolStripMenuItem = new ToolStripMenuItem();
            this.cxViewImageToolStripMenuItem = new ToolStripMenuItem();
            this.cxSaveImageToolStripMenuItem = new ToolStripMenuItem();
            this.cxRemoveImageToolStripMenuItem = new ToolStripMenuItem();
            this.BackPanel.SuspendLayout();
            this.UIPanel.SuspendLayout();
            ((ISupportInitialize)(this.ContactUserImage)).BeginInit();
            this.HeaderMenu.SuspendLayout();
            this.CXImageMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // BackPanel
            // 
            this.BackPanel.Controls.Add(this.BottomInfoLabel);
            this.BackPanel.Controls.Add(this.BtnAdd);
            this.BackPanel.Controls.Add(this.BtnDelete);
            this.BackPanel.Controls.Add(this.BtnUpdate);
            this.BackPanel.Controls.Add(this.ContactList);
            this.BackPanel.Controls.Add(this.UIPanel);
            this.BackPanel.Controls.Add(this.lblSearch);
            this.BackPanel.Controls.Add(this.textBoxSearch);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 24);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(10);
            this.BackPanel.Size = new Size(1008, 577);
            this.BackPanel.TabIndex = 1;
            // 
            // BottomInfoLabel
            // 
            this.BottomInfoLabel.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.BottomInfoLabel.BackColor = Color.White;
            this.BottomInfoLabel.BorderRadius = 5;
            this.BottomInfoLabel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.BottomInfoLabel.ImeMode = ImeMode.NoControl;
            this.BottomInfoLabel.Location = new Point(10, 535);
            this.BottomInfoLabel.Margin = new Padding(3);
            this.BottomInfoLabel.Name = "BottomInfoLabel";
            this.BottomInfoLabel.Padding = new Padding(5, 0, 5, 0);
            this.BottomInfoLabel.Size = new Size(281, 31);
            this.BottomInfoLabel.TabIndex = 6;
            this.BottomInfoLabel.Text = "N/A Contact";
            this.BottomInfoLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BtnAdd
            // 
            this.BtnAdd.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.BtnAdd.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnAdd.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnAdd.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnAdd.BorderRadius = 10;
            this.BtnAdd.BorderSize = 0;
            this.BtnAdd.Cursor = Cursors.Hand;
            this.BtnAdd.FlatAppearance.BorderSize = 0;
            this.BtnAdd.FlatStyle = FlatStyle.Flat;
            this.BtnAdd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnAdd.ForeColor = Color.White;
            this.BtnAdd.Location = new Point(10, 407);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Padding = new Padding(5, 0, 5, 0);
            this.BtnAdd.Size = new Size(281, 35);
            this.BtnAdd.TabIndex = 3;
            this.BtnAdd.Text = "Add";
            this.BtnAdd.TextColor = Color.White;
            this.BtnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnAdd.UseVisualStyleBackColor = false;
            this.BtnAdd.Click += new EventHandler(this.BtnAdd_Click);
            // 
            // BtnDelete
            // 
            this.BtnDelete.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.BtnDelete.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnDelete.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnDelete.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnDelete.BorderRadius = 10;
            this.BtnDelete.BorderSize = 0;
            this.BtnDelete.Cursor = Cursors.Hand;
            this.BtnDelete.FlatAppearance.BorderSize = 0;
            this.BtnDelete.FlatStyle = FlatStyle.Flat;
            this.BtnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnDelete.ForeColor = Color.White;
            this.BtnDelete.Location = new Point(10, 489);
            this.BtnDelete.Name = "BtnDelete";
            this.BtnDelete.Padding = new Padding(5, 0, 5, 0);
            this.BtnDelete.Size = new Size(281, 35);
            this.BtnDelete.TabIndex = 5;
            this.BtnDelete.Text = "Delete";
            this.BtnDelete.TextColor = Color.White;
            this.BtnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnDelete.UseVisualStyleBackColor = false;
            this.BtnDelete.Click += new EventHandler(this.BtnDelete_Click);
            // 
            // BtnUpdate
            // 
            this.BtnUpdate.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.BtnUpdate.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnUpdate.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnUpdate.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnUpdate.BorderRadius = 10;
            this.BtnUpdate.BorderSize = 0;
            this.BtnUpdate.Cursor = Cursors.Hand;
            this.BtnUpdate.FlatAppearance.BorderSize = 0;
            this.BtnUpdate.FlatStyle = FlatStyle.Flat;
            this.BtnUpdate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnUpdate.ForeColor = Color.White;
            this.BtnUpdate.Location = new Point(10, 448);
            this.BtnUpdate.Name = "BtnUpdate";
            this.BtnUpdate.Padding = new Padding(5, 0, 5, 0);
            this.BtnUpdate.Size = new Size(281, 35);
            this.BtnUpdate.TabIndex = 4;
            this.BtnUpdate.Text = "Update";
            this.BtnUpdate.TextColor = Color.White;
            this.BtnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnUpdate.UseVisualStyleBackColor = false;
            this.BtnUpdate.Click += new EventHandler(this.BtnUpdate_Click);
            // 
            // ContactList
            // 
            this.ContactList.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left)));
            this.ContactList.BorderStyle = BorderStyle.FixedSingle;
            this.ContactList.Cursor = Cursors.Hand;
            this.ContactList.DrawMode = DrawMode.OwnerDrawFixed;
            this.ContactList.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.ContactList.FormattingEnabled = true;
            this.ContactList.HorizontalExtent = 10;
            this.ContactList.HorizontalScrollbar = true;
            this.ContactList.IntegralHeight = false;
            this.ContactList.ItemHeight = 22;
            this.ContactList.Location = new Point(10, 67);
            this.ContactList.Name = "ContactList";
            this.ContactList.SelectedBackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.ContactList.SelectedForeColor = Color.White;
            this.ContactList.Size = new Size(281, 334);
            this.ContactList.TabIndex = 2;
            this.ContactList.SelectedIndexChanged += new EventHandler(this.ContactList_SelectedIndexChanged);
            this.ContactList.KeyDown += new KeyEventHandler(this.ContactList_KeyDown);
            this.ContactList.PreviewKeyDown += new PreviewKeyDownEventHandler(this.ContactList_PreviewKeyDown);
            // 
            // UIPanel
            // 
            this.UIPanel.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.UIPanel.BackColor = Color.White;
            this.UIPanel.BorderColor = Color.DodgerBlue;
            this.UIPanel.BorderRadius = 5;
            this.UIPanel.BorderSize = 0;
            this.UIPanel.Controls.Add(this.BtnOpenAdressWindow);
            this.UIPanel.Controls.Add(this.dateTimePickerBirthday);
            this.UIPanel.Controls.Add(this.ContactUserImage);
            this.UIPanel.Controls.Add(this.lblFirstName);
            this.UIPanel.Controls.Add(this.lblMiddleName);
            this.UIPanel.Controls.Add(this.lblProfileImage);
            this.UIPanel.Controls.Add(this.lblLastName);
            this.UIPanel.Controls.Add(this.lblNote);
            this.UIPanel.Controls.Add(this.lblBirthday);
            this.UIPanel.Controls.Add(this.textBoxAddress);
            this.UIPanel.Controls.Add(this.lblWebsite);
            this.UIPanel.Controls.Add(this.lblPhoneCell);
            this.UIPanel.Controls.Add(this.textBoxOrganization);
            this.UIPanel.Controls.Add(this.lblOrganization);
            this.UIPanel.Controls.Add(this.lblPhoneHome);
            this.UIPanel.Controls.Add(this.textBoxNote);
            this.UIPanel.Controls.Add(this.lblAdress);
            this.UIPanel.Controls.Add(this.textBoxWebsite);
            this.UIPanel.Controls.Add(this.lblPhoneWork);
            this.UIPanel.Controls.Add(this.textBoxEmail3);
            this.UIPanel.Controls.Add(this.lblMail3);
            this.UIPanel.Controls.Add(this.textBoxFirstName);
            this.UIPanel.Controls.Add(this.textBoxEmail2);
            this.UIPanel.Controls.Add(this.lblMail1);
            this.UIPanel.Controls.Add(this.textBoxMiddleName);
            this.UIPanel.Controls.Add(this.lblMail2);
            this.UIPanel.Controls.Add(this.textBoxLastName);
            this.UIPanel.Controls.Add(this.textBoxPhoneWork);
            this.UIPanel.Controls.Add(this.textBoxPhoneHome);
            this.UIPanel.Controls.Add(this.textBoxPhoneMobile);
            this.UIPanel.Controls.Add(this.textBoxEmail1);
            this.UIPanel.Location = new Point(297, 13);
            this.UIPanel.Name = "UIPanel";
            this.UIPanel.Padding = new Padding(10);
            this.UIPanel.Size = new Size(700, 552);
            this.UIPanel.TabIndex = 7;
            // 
            // BtnOpenAdressWindow
            // 
            this.BtnOpenAdressWindow.BackColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnOpenAdressWindow.BackgroundColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnOpenAdressWindow.BorderColor = Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this.BtnOpenAdressWindow.BorderRadius = 5;
            this.BtnOpenAdressWindow.BorderSize = 0;
            this.BtnOpenAdressWindow.Cursor = Cursors.Hand;
            this.BtnOpenAdressWindow.FlatAppearance.BorderSize = 0;
            this.BtnOpenAdressWindow.FlatStyle = FlatStyle.Flat;
            this.BtnOpenAdressWindow.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.BtnOpenAdressWindow.ForeColor = Color.White;
            this.BtnOpenAdressWindow.Location = new Point(236, 321);
            this.BtnOpenAdressWindow.Name = "BtnOpenAdressWindow";
            this.BtnOpenAdressWindow.Padding = new Padding(5, 0, 5, 0);
            this.BtnOpenAdressWindow.Size = new Size(28, 28);
            this.BtnOpenAdressWindow.TabIndex = 35;
            this.BtnOpenAdressWindow.TextColor = Color.White;
            this.BtnOpenAdressWindow.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnOpenAdressWindow.UseVisualStyleBackColor = false;
            this.BtnOpenAdressWindow.Click += new EventHandler(this.BtnOpenAdressWindow_Click);
            // 
            // dateTimePickerBirthday
            // 
            this.dateTimePickerBirthday.BorderColor = SystemColors.ControlDark;
            this.dateTimePickerBirthday.ButtonColor = SystemColors.ButtonShadow;
            this.dateTimePickerBirthday.CalendarForeColor = SystemColors.WindowText;
            this.dateTimePickerBirthday.Cursor = Cursors.Hand;
            this.dateTimePickerBirthday.DisabledBackColor = SystemColors.Control;
            this.dateTimePickerBirthday.DisabledButtonColor = SystemColors.ControlDark;
            this.dateTimePickerBirthday.DisabledForeColor = SystemColors.GrayText;
            this.dateTimePickerBirthday.FocusedBorderColor = Color.DodgerBlue;
            this.dateTimePickerBirthday.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.dateTimePickerBirthday.Location = new Point(237, 106);
            this.dateTimePickerBirthday.Name = "dateTimePickerBirthday";
            this.dateTimePickerBirthday.Size = new Size(300, 25);
            this.dateTimePickerBirthday.TabIndex = 7;
            // 
            // ContactUserImage
            // 
            this.ContactUserImage.BackColor = SystemColors.Control;
            this.ContactUserImage.BorderStyle = BorderStyle.FixedSingle;
            this.ContactUserImage.Cursor = Cursors.Hand;
            this.ContactUserImage.Location = new Point(237, 447);
            this.ContactUserImage.Name = "ContactUserImage";
            this.ContactUserImage.Size = new Size(162, 91);
            this.ContactUserImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.ContactUserImage.TabIndex = 30;
            this.ContactUserImage.TabStop = false;
            this.ContactUserImage.MouseUp += new MouseEventHandler(this.ContactUserImage_MouseUp);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.BackColor = Color.Transparent;
            this.lblFirstName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblFirstName.ImeMode = ImeMode.NoControl;
            this.lblFirstName.Location = new Point(10, 16);
            this.lblFirstName.Margin = new Padding(0, 0, 3, 0);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new Size(33, 19);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "Adı:";
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.BackColor = Color.Transparent;
            this.lblMiddleName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblMiddleName.ImeMode = ImeMode.NoControl;
            this.lblMiddleName.Location = new Point(10, 47);
            this.lblMiddleName.Margin = new Padding(0, 0, 3, 0);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new Size(71, 19);
            this.lblMiddleName.TabIndex = 2;
            this.lblMiddleName.Text = "İkinci Adı:";
            // 
            // lblProfileImage
            // 
            this.lblProfileImage.AutoSize = true;
            this.lblProfileImage.BackColor = Color.Transparent;
            this.lblProfileImage.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblProfileImage.ImeMode = ImeMode.NoControl;
            this.lblProfileImage.Location = new Point(10, 483);
            this.lblProfileImage.Margin = new Padding(0, 0, 3, 0);
            this.lblProfileImage.Name = "lblProfileImage";
            this.lblProfileImage.Size = new Size(94, 19);
            this.lblProfileImage.TabIndex = 29;
            this.lblProfileImage.Text = "Profil Görseli:";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.BackColor = Color.Transparent;
            this.lblLastName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblLastName.ImeMode = ImeMode.NoControl;
            this.lblLastName.Location = new Point(10, 78);
            this.lblLastName.Margin = new Padding(0, 0, 3, 0);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new Size(54, 19);
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Text = "Soyadı:";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.BackColor = Color.Transparent;
            this.lblNote.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblNote.ImeMode = ImeMode.NoControl;
            this.lblNote.Location = new Point(10, 419);
            this.lblNote.Margin = new Padding(0, 0, 3, 0);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new Size(36, 19);
            this.lblNote.TabIndex = 27;
            this.lblNote.Text = "Not:";
            // 
            // lblBirthday
            // 
            this.lblBirthday.AutoSize = true;
            this.lblBirthday.BackColor = Color.Transparent;
            this.lblBirthday.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblBirthday.ImeMode = ImeMode.NoControl;
            this.lblBirthday.Location = new Point(10, 109);
            this.lblBirthday.Margin = new Padding(0, 0, 3, 0);
            this.lblBirthday.Name = "lblBirthday";
            this.lblBirthday.Size = new Size(97, 19);
            this.lblBirthday.TabIndex = 6;
            this.lblBirthday.Text = "Doğum Tarihi:";
            // 
            // textBoxAddress
            // 
            this.textBoxAddress.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxAddress.BackColor = SystemColors.Control;
            this.textBoxAddress.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxAddress.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxAddress.Location = new Point(270, 323);
            this.textBoxAddress.Name = "textBoxAddress";
            this.textBoxAddress.Size = new Size(417, 25);
            this.textBoxAddress.TabIndex = 22;
            this.textBoxAddress.KeyPress += new KeyPressEventHandler(this.TextBoxAddress_KeyPress);
            // 
            // lblWebsite
            // 
            this.lblWebsite.AutoSize = true;
            this.lblWebsite.BackColor = Color.Transparent;
            this.lblWebsite.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblWebsite.ImeMode = ImeMode.NoControl;
            this.lblWebsite.Location = new Point(10, 388);
            this.lblWebsite.Margin = new Padding(0, 0, 3, 0);
            this.lblWebsite.Name = "lblWebsite";
            this.lblWebsite.Size = new Size(63, 19);
            this.lblWebsite.TabIndex = 25;
            this.lblWebsite.Text = "Website:";
            // 
            // lblPhoneCell
            // 
            this.lblPhoneCell.AutoSize = true;
            this.lblPhoneCell.BackColor = Color.Transparent;
            this.lblPhoneCell.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblPhoneCell.ImeMode = ImeMode.NoControl;
            this.lblPhoneCell.Location = new Point(10, 140);
            this.lblPhoneCell.Margin = new Padding(0, 0, 3, 0);
            this.lblPhoneCell.Name = "lblPhoneCell";
            this.lblPhoneCell.Size = new Size(94, 19);
            this.lblPhoneCell.TabIndex = 8;
            this.lblPhoneCell.Text = "Cep Telefonu:";
            // 
            // textBoxOrganization
            // 
            this.textBoxOrganization.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxOrganization.BackColor = SystemColors.Control;
            this.textBoxOrganization.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxOrganization.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxOrganization.Location = new Point(237, 354);
            this.textBoxOrganization.Name = "textBoxOrganization";
            this.textBoxOrganization.Size = new Size(450, 25);
            this.textBoxOrganization.TabIndex = 24;
            // 
            // lblOrganization
            // 
            this.lblOrganization.AutoSize = true;
            this.lblOrganization.BackColor = Color.Transparent;
            this.lblOrganization.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblOrganization.ImeMode = ImeMode.NoControl;
            this.lblOrganization.Location = new Point(10, 357);
            this.lblOrganization.Margin = new Padding(0, 0, 3, 0);
            this.lblOrganization.Name = "lblOrganization";
            this.lblOrganization.Size = new Size(98, 19);
            this.lblOrganization.TabIndex = 23;
            this.lblOrganization.Text = "Organizasyon:";
            // 
            // lblPhoneHome
            // 
            this.lblPhoneHome.AutoSize = true;
            this.lblPhoneHome.BackColor = Color.Transparent;
            this.lblPhoneHome.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblPhoneHome.ImeMode = ImeMode.NoControl;
            this.lblPhoneHome.Location = new Point(10, 171);
            this.lblPhoneHome.Margin = new Padding(0, 0, 3, 0);
            this.lblPhoneHome.Name = "lblPhoneHome";
            this.lblPhoneHome.Size = new Size(84, 19);
            this.lblPhoneHome.TabIndex = 10;
            this.lblPhoneHome.Text = "Ev Telefonu:";
            // 
            // textBoxNote
            // 
            this.textBoxNote.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxNote.BackColor = SystemColors.Control;
            this.textBoxNote.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxNote.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxNote.Location = new Point(237, 416);
            this.textBoxNote.Name = "textBoxNote";
            this.textBoxNote.Size = new Size(450, 25);
            this.textBoxNote.TabIndex = 28;
            // 
            // lblAdress
            // 
            this.lblAdress.AutoSize = true;
            this.lblAdress.BackColor = Color.Transparent;
            this.lblAdress.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblAdress.ImeMode = ImeMode.NoControl;
            this.lblAdress.Location = new Point(10, 326);
            this.lblAdress.Margin = new Padding(0, 0, 3, 0);
            this.lblAdress.Name = "lblAdress";
            this.lblAdress.Size = new Size(51, 19);
            this.lblAdress.TabIndex = 20;
            this.lblAdress.Text = "Adresi:";
            // 
            // textBoxWebsite
            // 
            this.textBoxWebsite.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxWebsite.BackColor = SystemColors.Control;
            this.textBoxWebsite.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxWebsite.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxWebsite.Location = new Point(237, 385);
            this.textBoxWebsite.Name = "textBoxWebsite";
            this.textBoxWebsite.Size = new Size(450, 25);
            this.textBoxWebsite.TabIndex = 26;
            // 
            // lblPhoneWork
            // 
            this.lblPhoneWork.AutoSize = true;
            this.lblPhoneWork.BackColor = Color.Transparent;
            this.lblPhoneWork.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblPhoneWork.ImeMode = ImeMode.NoControl;
            this.lblPhoneWork.Location = new Point(10, 202);
            this.lblPhoneWork.Margin = new Padding(0, 0, 3, 0);
            this.lblPhoneWork.Name = "lblPhoneWork";
            this.lblPhoneWork.Size = new Size(80, 19);
            this.lblPhoneWork.TabIndex = 12;
            this.lblPhoneWork.Text = "İş Telefonu:";
            // 
            // textBoxEmail3
            // 
            this.textBoxEmail3.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxEmail3.BackColor = SystemColors.Control;
            this.textBoxEmail3.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxEmail3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxEmail3.Location = new Point(237, 292);
            this.textBoxEmail3.Name = "textBoxEmail3";
            this.textBoxEmail3.Size = new Size(450, 25);
            this.textBoxEmail3.TabIndex = 19;
            // 
            // lblMail3
            // 
            this.lblMail3.AutoSize = true;
            this.lblMail3.BackColor = Color.Transparent;
            this.lblMail3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblMail3.ImeMode = ImeMode.NoControl;
            this.lblMail3.Location = new Point(10, 295);
            this.lblMail3.Margin = new Padding(0, 0, 3, 0);
            this.lblMail3.Name = "lblMail3";
            this.lblMail3.Size = new Size(65, 19);
            this.lblMail3.TabIndex = 18;
            this.lblMail3.Text = "E-Mail 3:";
            // 
            // textBoxFirstName
            // 
            this.textBoxFirstName.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxFirstName.BackColor = SystemColors.Control;
            this.textBoxFirstName.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxFirstName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxFirstName.Location = new Point(237, 13);
            this.textBoxFirstName.Name = "textBoxFirstName";
            this.textBoxFirstName.Size = new Size(450, 25);
            this.textBoxFirstName.TabIndex = 1;
            // 
            // textBoxEmail2
            // 
            this.textBoxEmail2.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxEmail2.BackColor = SystemColors.Control;
            this.textBoxEmail2.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxEmail2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxEmail2.Location = new Point(237, 261);
            this.textBoxEmail2.Name = "textBoxEmail2";
            this.textBoxEmail2.Size = new Size(450, 25);
            this.textBoxEmail2.TabIndex = 17;
            // 
            // lblMail1
            // 
            this.lblMail1.AutoSize = true;
            this.lblMail1.BackColor = Color.Transparent;
            this.lblMail1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblMail1.ImeMode = ImeMode.NoControl;
            this.lblMail1.Location = new Point(10, 233);
            this.lblMail1.Margin = new Padding(0, 0, 3, 0);
            this.lblMail1.Name = "lblMail1";
            this.lblMail1.Size = new Size(63, 19);
            this.lblMail1.TabIndex = 14;
            this.lblMail1.Text = "E-Mail 1:";
            // 
            // textBoxMiddleName
            // 
            this.textBoxMiddleName.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxMiddleName.BackColor = SystemColors.Control;
            this.textBoxMiddleName.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxMiddleName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxMiddleName.Location = new Point(237, 44);
            this.textBoxMiddleName.Name = "textBoxMiddleName";
            this.textBoxMiddleName.Size = new Size(450, 25);
            this.textBoxMiddleName.TabIndex = 3;
            // 
            // lblMail2
            // 
            this.lblMail2.AutoSize = true;
            this.lblMail2.BackColor = Color.Transparent;
            this.lblMail2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblMail2.ImeMode = ImeMode.NoControl;
            this.lblMail2.Location = new Point(10, 264);
            this.lblMail2.Margin = new Padding(0, 0, 3, 0);
            this.lblMail2.Name = "lblMail2";
            this.lblMail2.Size = new Size(65, 19);
            this.lblMail2.TabIndex = 16;
            this.lblMail2.Text = "E-Mail 2:";
            // 
            // textBoxLastName
            // 
            this.textBoxLastName.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxLastName.BackColor = SystemColors.Control;
            this.textBoxLastName.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxLastName.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxLastName.Location = new Point(237, 75);
            this.textBoxLastName.Name = "textBoxLastName";
            this.textBoxLastName.Size = new Size(450, 25);
            this.textBoxLastName.TabIndex = 5;
            // 
            // textBoxPhoneWork
            // 
            this.textBoxPhoneWork.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxPhoneWork.BackColor = SystemColors.Control;
            this.textBoxPhoneWork.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxPhoneWork.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxPhoneWork.Location = new Point(237, 199);
            this.textBoxPhoneWork.Name = "textBoxPhoneWork";
            this.textBoxPhoneWork.Size = new Size(450, 25);
            this.textBoxPhoneWork.TabIndex = 13;
            // 
            // textBoxPhoneHome
            // 
            this.textBoxPhoneHome.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxPhoneHome.BackColor = SystemColors.Control;
            this.textBoxPhoneHome.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxPhoneHome.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxPhoneHome.Location = new Point(237, 168);
            this.textBoxPhoneHome.Name = "textBoxPhoneHome";
            this.textBoxPhoneHome.Size = new Size(450, 25);
            this.textBoxPhoneHome.TabIndex = 11;
            // 
            // textBoxPhoneMobile
            // 
            this.textBoxPhoneMobile.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxPhoneMobile.BackColor = SystemColors.Control;
            this.textBoxPhoneMobile.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxPhoneMobile.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxPhoneMobile.Location = new Point(237, 137);
            this.textBoxPhoneMobile.Name = "textBoxPhoneMobile";
            this.textBoxPhoneMobile.Size = new Size(450, 25);
            this.textBoxPhoneMobile.TabIndex = 9;
            // 
            // textBoxEmail1
            // 
            this.textBoxEmail1.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.textBoxEmail1.BackColor = SystemColors.Control;
            this.textBoxEmail1.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxEmail1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxEmail1.Location = new Point(237, 230);
            this.textBoxEmail1.Name = "textBoxEmail1";
            this.textBoxEmail1.Size = new Size(450, 25);
            this.textBoxEmail1.TabIndex = 15;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = Color.Transparent;
            this.lblSearch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.lblSearch.ImeMode = ImeMode.NoControl;
            this.lblSearch.Location = new Point(7, 10);
            this.lblSearch.Margin = new Padding(0, 0, 3, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new Size(33, 19);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Ara:";
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxSearch.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.textBoxSearch.Location = new Point(10, 34);
            this.textBoxSearch.Margin = new Padding(3, 3, 3, 5);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new Size(281, 25);
            this.textBoxSearch.TabIndex = 1;
            this.textBoxSearch.TextChanged += new EventHandler(this.TextBoxSearch_TextChanged);
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.vCardVersionToolStripMenuItem,
            this.sortingModeToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(0, 0);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(1008, 24);
            this.HeaderMenu.TabIndex = 0;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.importFileToolStripMenuItem,
            this.exportFileToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // importFileToolStripMenuItem
            // 
            this.importFileToolStripMenuItem.Name = "importFileToolStripMenuItem";
            this.importFileToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.N)));
            this.importFileToolStripMenuItem.Size = new Size(174, 22);
            this.importFileToolStripMenuItem.Text = "Import File";
            this.importFileToolStripMenuItem.Click += new EventHandler(this.ImportFileToolStripMenuItem_Click);
            // 
            // exportFileToolStripMenuItem
            // 
            this.exportFileToolStripMenuItem.Name = "exportFileToolStripMenuItem";
            this.exportFileToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.S)));
            this.exportFileToolStripMenuItem.Size = new Size(174, 22);
            this.exportFileToolStripMenuItem.Text = "Export File";
            this.exportFileToolStripMenuItem.Click += new EventHandler(this.ExportFileToolStripMenuItem_Click);
            // 
            // vCardVersionToolStripMenuItem
            // 
            this.vCardVersionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.vcard21ToolStripMenuItem,
            this.vcard30ToolStripMenuItem,
            this.vcard40ToolStripMenuItem});
            this.vCardVersionToolStripMenuItem.Name = "vCardVersionToolStripMenuItem";
            this.vCardVersionToolStripMenuItem.Size = new Size(89, 20);
            this.vCardVersionToolStripMenuItem.Text = "VCardVersion";
            // 
            // vcard21ToolStripMenuItem
            // 
            this.vcard21ToolStripMenuItem.Name = "vcard21ToolStripMenuItem";
            this.vcard21ToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.D2)));
            this.vcard21ToolStripMenuItem.Size = new Size(158, 22);
            this.vcard21ToolStripMenuItem.Text = "vcard2.1";
            this.vcard21ToolStripMenuItem.Click += new EventHandler(this.Vcard21ToolStripMenuItem_Click);
            // 
            // vcard30ToolStripMenuItem
            // 
            this.vcard30ToolStripMenuItem.Name = "vcard30ToolStripMenuItem";
            this.vcard30ToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.D3)));
            this.vcard30ToolStripMenuItem.Size = new Size(158, 22);
            this.vcard30ToolStripMenuItem.Text = "vcard3.0";
            this.vcard30ToolStripMenuItem.Click += new EventHandler(this.Vcard30ToolStripMenuItem_Click);
            // 
            // vcard40ToolStripMenuItem
            // 
            this.vcard40ToolStripMenuItem.Name = "vcard40ToolStripMenuItem";
            this.vcard40ToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.D4)));
            this.vcard40ToolStripMenuItem.Size = new Size(158, 22);
            this.vcard40ToolStripMenuItem.Text = "vcard4.0";
            this.vcard40ToolStripMenuItem.Click += new EventHandler(this.Vcard40ToolStripMenuItem_Click);
            // 
            // sortingModeToolStripMenuItem
            // 
            this.sortingModeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.sortingFullNameToolStripMenuItem,
            this.sortingFirstNameToolStripMenuItem,
            this.sortingLastNameToolStripMenuItem,
            this.sortingPhoneToolStripMenuItem});
            this.sortingModeToolStripMenuItem.Name = "sortingModeToolStripMenuItem";
            this.sortingModeToolStripMenuItem.Size = new Size(88, 20);
            this.sortingModeToolStripMenuItem.Text = "SortingMode";
            // 
            // sortingFullNameToolStripMenuItem
            // 
            this.sortingFullNameToolStripMenuItem.Checked = true;
            this.sortingFullNameToolStripMenuItem.CheckState = CheckState.Checked;
            this.sortingFullNameToolStripMenuItem.Name = "sortingFullNameToolStripMenuItem";
            this.sortingFullNameToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D1)));
            this.sortingFullNameToolStripMenuItem.Size = new Size(238, 22);
            this.sortingFullNameToolStripMenuItem.Text = "SortingFullName";
            this.sortingFullNameToolStripMenuItem.Click += new EventHandler(this.SortingFullNameToolStripMenuItem_Click);
            // 
            // sortingFirstNameToolStripMenuItem
            // 
            this.sortingFirstNameToolStripMenuItem.Name = "sortingFirstNameToolStripMenuItem";
            this.sortingFirstNameToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D2)));
            this.sortingFirstNameToolStripMenuItem.Size = new Size(238, 22);
            this.sortingFirstNameToolStripMenuItem.Text = "SortingFirstName";
            this.sortingFirstNameToolStripMenuItem.Click += new EventHandler(this.SortingFirstNameToolStripMenuItem_Click);
            // 
            // sortingLastNameToolStripMenuItem
            // 
            this.sortingLastNameToolStripMenuItem.Name = "sortingLastNameToolStripMenuItem";
            this.sortingLastNameToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D3)));
            this.sortingLastNameToolStripMenuItem.Size = new Size(238, 22);
            this.sortingLastNameToolStripMenuItem.Text = "SortingLastName";
            this.sortingLastNameToolStripMenuItem.Click += new EventHandler(this.SortingLastNameToolStripMenuItem_Click);
            // 
            // sortingPhoneToolStripMenuItem
            // 
            this.sortingPhoneToolStripMenuItem.Name = "sortingPhoneToolStripMenuItem";
            this.sortingPhoneToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Shift) 
            | Keys.D4)));
            this.sortingPhoneToolStripMenuItem.Size = new Size(238, 22);
            this.sortingPhoneToolStripMenuItem.Text = "SortingPhone";
            this.sortingPhoneToolStripMenuItem.Click += new EventHandler(this.SortingPhoneToolStripMenuItem_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(167, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(167, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(134, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(134, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(134, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(134, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(134, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(134, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(134, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(134, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(134, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(134, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(134, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(134, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(134, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(134, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(134, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(167, 22);
            this.startupToolStripMenuItem.Text = "Startup";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(167, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "checkupdate";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // MainToolTip
            // 
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // CXImageMenu
            // 
            this.CXImageMenu.Items.AddRange(new ToolStripItem[] {
            this.cxImageSelectToolStripMenuItem,
            this.cxViewImageToolStripMenuItem,
            this.cxSaveImageToolStripMenuItem,
            this.cxRemoveImageToolStripMenuItem});
            this.CXImageMenu.Name = "contextMenuStrip1";
            this.CXImageMenu.Size = new Size(164, 92);
            // 
            // cxImageSelectToolStripMenuItem
            // 
            this.cxImageSelectToolStripMenuItem.Name = "cxImageSelectToolStripMenuItem";
            this.cxImageSelectToolStripMenuItem.Size = new Size(163, 22);
            this.cxImageSelectToolStripMenuItem.Text = "CxImageSelect";
            this.cxImageSelectToolStripMenuItem.Click += new EventHandler(this.CxImageSelectToolStripMenuItem_Click);
            // 
            // cxViewImageToolStripMenuItem
            // 
            this.cxViewImageToolStripMenuItem.Name = "cxViewImageToolStripMenuItem";
            this.cxViewImageToolStripMenuItem.Size = new Size(163, 22);
            this.cxViewImageToolStripMenuItem.Text = "CxViewImage";
            this.cxViewImageToolStripMenuItem.Click += new EventHandler(this.CxViewImageToolStripMenuItem_Click);
            // 
            // cxSaveImageToolStripMenuItem
            // 
            this.cxSaveImageToolStripMenuItem.Name = "cxSaveImageToolStripMenuItem";
            this.cxSaveImageToolStripMenuItem.Size = new Size(163, 22);
            this.cxSaveImageToolStripMenuItem.Text = "CxSaveImage";
            this.cxSaveImageToolStripMenuItem.Click += new EventHandler(this.CxSaveImageToolStripMenuItem_Click);
            // 
            // cxRemoveImageToolStripMenuItem
            // 
            this.cxRemoveImageToolStripMenuItem.Name = "cxRemoveImageToolStripMenuItem";
            this.cxRemoveImageToolStripMenuItem.Size = new Size(163, 22);
            this.cxRemoveImageToolStripMenuItem.Text = "CxRemoveImage";
            this.cxRemoveImageToolStripMenuItem.Click += new EventHandler(this.CxRemoveImageToolStripMenuItem_Click);
            // 
            // VCardixMain
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.BackPanel);
            this.Controls.Add(this.HeaderMenu);
            this.DoubleBuffered = true;
            this.Icon = Resources.VCardixLogo;
            this.MainMenuStrip = this.HeaderMenu;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "VCardixMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "VCardix";
            this.FormClosing += new FormClosingEventHandler(this.VCardix_FormClosing);
            this.Load += new EventHandler(this.VCardix_Load);
            this.DragDrop += new DragEventHandler(this.VCardix_DragDrop);
            this.DragEnter += new DragEventHandler(this.VCardix_DragEnter);
            this.BackPanel.ResumeLayout(false);
            this.BackPanel.PerformLayout();
            this.UIPanel.ResumeLayout(false);
            this.UIPanel.PerformLayout();
            ((ISupportInitialize)(this.ContactUserImage)).EndInit();
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.CXImageMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Panel BackPanel;
        internal Label lblProfileImage;
        internal Label lblNote;
        internal Label lblWebsite;
        internal Label lblOrganization;
        internal Label lblAdress;
        internal Label lblMail3;
        internal Label lblMail2;
        internal Label lblMail1;
        internal Label lblPhoneWork;
        internal Label lblPhoneHome;
        internal Label lblPhoneCell;
        internal Label lblBirthday;
        internal Label lblLastName;
        internal Label lblMiddleName;
        internal Label lblFirstName;
        private TextBox textBoxSearch;
        private TextBox textBoxOrganization;
        private TextBox textBoxNote;
        private TextBox textBoxWebsite;
        private TextBox textBoxEmail3;
        private TextBox textBoxFirstName;
        private TextBox textBoxEmail2;
        private TextBox textBoxMiddleName;
        private TextBox textBoxLastName;
        private TextBox textBoxPhoneMobile;
        private TextBox textBoxEmail1;
        private TextBox textBoxPhoneHome;
        private TextBox textBoxPhoneWork;
        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem importFileToolStripMenuItem;
        private ToolStripMenuItem exportFileToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem vCardVersionToolStripMenuItem;
        private ToolStripMenuItem vcard21ToolStripMenuItem;
        private ToolStripMenuItem vcard30ToolStripMenuItem;
        private ToolStripMenuItem vcard40ToolStripMenuItem;
        internal Label lblSearch;
        private TSCustomPanel UIPanel;
        private ToolTip MainToolTip;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        public TextBox textBoxAddress;
        private ContextMenuStrip CXImageMenu;
        private ToolStripMenuItem cxImageSelectToolStripMenuItem;
        private ToolStripMenuItem cxViewImageToolStripMenuItem;
        private ToolStripMenuItem cxRemoveImageToolStripMenuItem;
        private ToolStripMenuItem sortingModeToolStripMenuItem;
        private ToolStripMenuItem sortingFullNameToolStripMenuItem;
        private ToolStripMenuItem sortingLastNameToolStripMenuItem;
        private ToolStripMenuItem sortingFirstNameToolStripMenuItem;
        private ToolStripMenuItem sortingPhoneToolStripMenuItem;
        private ToolStripMenuItem cxSaveImageToolStripMenuItem;
        private TSCustomListBox ContactList;
        private PictureBox ContactUserImage;
        private TSCustomDateTimePicker dateTimePickerBirthday;
        private TSCustomButton BtnUpdate;
        private TSCustomButton BtnAdd;
        private TSCustomButton BtnDelete;
        public TSCustomButton BtnOpenAdressWindow;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        internal TSCustomLabel BottomInfoLabel;
        private ToolStripMenuItem donateToolStripMenuItem;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem dutchToolStripMenuItem;
    }
}

