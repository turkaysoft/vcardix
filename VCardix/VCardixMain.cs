// ======================================================================================================
// VCardix - vCard, CSV and JSON Contact Manager Software
// © Copyright 2025-2027, Eray Türkay.
// Publisher: Türkaysoft
// Project Type: Open Source
// License: MIT License
// Website: https://turkaysoft.com
// GitHub: https://github.com/turkaysoft/vcardix
// ======================================================================================================

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSUpdaterIntegration;
using VCardix.Properties;
// TS MODULES
using static VCardix.TSModules;
using static VCardix.VCardixModule;

namespace VCardix
{
    public partial class VCardixMain : Form
    {
        // VCARD MANAGER
        // ======================================================================================================
        readonly VCardixModule VCardManager = new VCardixModule();
        public VCardixMain()
        {
            InitializeComponent();
            VCardManager.CurrentVersion = VCardVersionChanger(VCardVersion.V30);
            // LANGUAGE SET TAGS
            // ==================
            arabicToolStripMenuItem.Tag = "ar";
            chineseToolStripMenuItem.Tag = "zh";
            englishToolStripMenuItem.Tag = "en";
            dutchToolStripMenuItem.Tag = "nl";
            frenchToolStripMenuItem.Tag = "fr";
            germanToolStripMenuItem.Tag = "de";
            hindiToolStripMenuItem.Tag = "hi";
            italianToolStripMenuItem.Tag = "it";
            japaneseToolStripMenuItem.Tag = "ja";
            koreanToolStripMenuItem.Tag = "ko";
            polishToolStripMenuItem.Tag = "pl";
            portugueseToolStripMenuItem.Tag = "pt";
            russianToolStripMenuItem.Tag = "ru";
            spanishToolStripMenuItem.Tag = "es";
            turkishToolStripMenuItem.Tag = "tr";
            // LANGUAGE SET EVENTS
            // ==================
            arabicToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            chineseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            englishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            dutchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            frenchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            germanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            hindiToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            italianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            japaneseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            koreanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            polishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            portugueseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            russianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            spanishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            turkishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            // DYNAMIC THEME LISTENER
            // ==================
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
            // Set the flag to true when the user manually changes their birthdate
            dateTimePickerBirthday.ValueChanged += (s, e) => { if (autoSaveEnabled) { birthdayUserChanged = true; OnDataChanged(); } };
            // Set the flag to true when the user manually changes the address
            textBoxAddress.TextChanged += (s, e) => { if (autoSaveEnabled) { addressUserChanged = true; pendingStoredAddress = null; OnDataChanged(); } };
            // Monitor changes in all input fields (for dataChanged and autoSave)
            textBoxFirstName.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxMiddleName.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxLastName.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxPhoneMobile.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxPhoneHome.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxPhoneWork.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxEmail1.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxEmail2.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxEmail3.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxOrganization.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxWebsite.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
            textBoxNote.TextChanged += (s, e) => { if (autoSaveEnabled) OnDataChanged(); };
        }
        // GLOBAL VARIABLES
        // ======================================================================================================
        public static string lang, lang_path;
        public static int theme;

        // LOCAL VARIABLES
        // ======================================================================================================
        private int startup_status, themeSystem;
        private const int i_upload_size = VCardixModule.MaxPhotoBytes / (1024 * 1024);
        private bool save_status = true;
        private bool contactFileOperationInProgress;
        private bool saveOnCloseInProgress;
        // Tracks edits in the contact input controls, separate from export state.
        private bool dataChanged = false;
        // Auto-save mode: automatically updates when the selected person's field changes
        private bool autoSaveEnabled = true;
        // The ID of the last selected person (to track field changes)
        private Guid? lastSelectedContactId = null;
        // A flag that tracks whether the user has manually changed their date of birth
        private bool birthdayUserChanged = false;
        // A flag that tracks whether the user has manually changed the address
        private bool addressUserChanged = false;
        private string pendingStoredAddress;
        // ======================================================================================================
        // COLOR MODES
        static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer
        {
            public HeaderMenuColors() : base(new HeaderColors()) { }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale))
                {
                    anti_alias_pen.StartCap = LineCap.Round;
                    anti_alias_pen.EndCap = LineCap.Round;
                    anti_alias_pen.LineJoin = LineJoin.Round;
                    PointF p1 = new PointF(rect.Left + rect.Width * 0.18f, rect.Top + rect.Height * 0.52f);
                    PointF p2 = new PointF(rect.Left + rect.Width * 0.38f, rect.Top + rect.Height * 0.72f);
                    PointF p3 = new PointF(rect.Left + rect.Width * 0.78f, rect.Top + rect.Height * 0.28f);
                    g.DrawLines(anti_alias_pen, new[] { p1, p2, p3 });
                }
            }
        }
        private class HeaderColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => header_colors[0];
            public override Color MenuStripGradientEnd => header_colors[0];
            public override Color MenuItemSelected => header_colors[0];
            public override Color ToolStripDropDownBackground => header_colors[0];
            public override Color ImageMarginGradientBegin => header_colors[0];
            public override Color ImageMarginGradientEnd => header_colors[0];
            public override Color ImageMarginGradientMiddle => header_colors[0];
            public override Color MenuItemSelectedGradientBegin => header_colors[0];
            public override Color MenuItemSelectedGradientEnd => header_colors[0];
            public override Color MenuItemPressedGradientBegin => header_colors[0];
            public override Color MenuItemPressedGradientMiddle => header_colors[0];
            public override Color MenuItemPressedGradientEnd => header_colors[0];
            public override Color MenuItemBorder => header_colors[0];
            public override Color CheckBackground => header_colors[0];
            public override Color ButtonSelectedBorder => header_colors[0];
            public override Color CheckSelectedBackground => header_colors[0];
            public override Color CheckPressedBackground => header_colors[0];
            public override Color MenuBorder => header_colors[0];
            public override Color SeparatorLight => header_colors[1];
            public override Color SeparatorDark => header_colors[1];
        }
        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void RunSoftwareEngine()
        {
            try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
            // DOUBLE BUFFER TABLE
            // THEME - LANG - STARTUP MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
            //
            string lang_mode = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
            var languageFiles = new Dictionary<string, (object langResource, ToolStripMenuItem menuItem, bool fileExists)>{
                { "ar", (ts_lang_ar, arabicToolStripMenuItem, File.Exists(ts_lang_ar)) },
                { "zh", (ts_lang_zh, chineseToolStripMenuItem, File.Exists(ts_lang_zh)) },
                { "en", (ts_lang_en, englishToolStripMenuItem, File.Exists(ts_lang_en)) },
                { "nl", (ts_lang_nl, dutchToolStripMenuItem, File.Exists(ts_lang_nl)) },
                { "fr", (ts_lang_fr, frenchToolStripMenuItem, File.Exists(ts_lang_fr)) },
                { "de", (ts_lang_de, germanToolStripMenuItem, File.Exists(ts_lang_de)) },
                { "hi", (ts_lang_hi, hindiToolStripMenuItem, File.Exists(ts_lang_hi)) },
                { "it", (ts_lang_it, italianToolStripMenuItem, File.Exists(ts_lang_it)) },
                { "ja", (ts_lang_ja, japaneseToolStripMenuItem, File.Exists(ts_lang_ja)) },
                { "ko", (ts_lang_ko, koreanToolStripMenuItem, File.Exists(ts_lang_ko)) },
                { "pl", (ts_lang_pl, polishToolStripMenuItem, File.Exists(ts_lang_pl)) },
                { "pt", (ts_lang_pt, portugueseToolStripMenuItem, File.Exists(ts_lang_pt)) },
                { "ru", (ts_lang_ru, russianToolStripMenuItem, File.Exists(ts_lang_ru)) },
                { "es", (ts_lang_es, spanishToolStripMenuItem, File.Exists(ts_lang_es)) },
                { "tr", (ts_lang_tr, turkishToolStripMenuItem, File.Exists(ts_lang_tr)) },
            };
            foreach (var langLoader in languageFiles) { langLoader.Value.menuItem.Enabled = langLoader.Value.fileExists; }
            if (string.IsNullOrEmpty(lang_mode) || !languageFiles.TryGetValue(lang_mode, out var savedLanguage) || !savedLanguage.fileExists) lang_mode = "en";
            var (langResource, selectedMenuItem, _) = languageFiles[lang_mode];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int str_status) && (str_status == 0 || str_status == 1) ? str_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
            //
            BtnOpenAdressWindow.Height = textBoxAddress.Height + 2;
        }
        // MAIN TOOLTIP SETTINGS
        // ======================================================================================================
        private void MainToolTip_Draw(object sender, DrawToolTipEventArgs e) { e.DrawBackground(); e.DrawBorder(); e.DrawText(); }
        // DPI SCALING
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
            try
            {
                BtnOpenAdressWindow.Height = textBoxAddress.Height + 2;
            }
            catch { }
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld)
                    Theme_engine(theme);
                this.ResumeLayout(true);
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        // LOAD
        // ====================================================================================================== 
        private void VCardix_Load(object sender, EventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            HeaderMenu.Cursor = Cursors.Hand;
            CXImageMenu.Cursor = Cursors.Hand;
            // LOAD MODULE PRELOAD
            RunSoftwareEngine();
            ApplyDpiScaling();
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
        }
        // GET PERSON DATA FROM INPUTS
        // ====================================================================================================== 
        private PrefixModule GetContactFromInputs(PrefixModule selectedContact = null)
        {
            selectedContact = selectedContact ?? ContactList.SelectedItem as PrefixModule;
            var contact = new PrefixModule
            {
                Id = selectedContact?.Id ?? Guid.NewGuid(),
                FirstName = textBoxFirstName.Text,
                MiddleName = textBoxMiddleName.Text,
                LastName = textBoxLastName.Text,
                // Save the birth date only if the user has manually changed it
                Birthday = birthdayUserChanged ? (dateTimePickerBirthday.Checked ? (DateTime?)dateTimePickerBirthday.Value.Date : null) : selectedContact?.Birthday,
                PhoneMobile = textBoxPhoneMobile.Text,
                PhoneHome = textBoxPhoneHome.Text,
                PhoneWork = textBoxPhoneWork.Text,
                Email1 = textBoxEmail1.Text,
                Email2 = textBoxEmail2.Text,
                Email3 = textBoxEmail3.Text,
                // Save the address only if the user has manually changed it (converted to stored RFC 6350 form)
                Address = addressUserChanged ? (pendingStoredAddress ?? VCardixModule.AddressForStorage(textBoxAddress.Text)) : (selectedContact?.Address ?? ""),
                Organization = textBoxOrganization.Text,
                Website = textBoxWebsite.Text,
                Note = textBoxNote.Text,
                PhotoBase64 = selectedContact?.PhotoBase64
            };
            return contact;
        }
        // DATA CHANGE MONITORING
        // ======================================================================================================
        // Called whenever any input field changes
        private void OnDataChanged()
        {
            dataChanged = true;
            save_status = false;
        }
        // Apply field edits to the contact whose details are displayed. When a selection
        // change fires, SelectedItem already refers to the next contact.
        private void AutoSaveCurrentContact()
        {
            if (!autoSaveEnabled || !dataChanged || !lastSelectedContactId.HasValue) return;
            var previous = VCardManager.ContactsList.FirstOrDefault(c => c.Id == lastSelectedContactId.Value);
            if (previous == null) return;
            if (VCardManager.UpdateContact(previous.Id, GetContactFromInputs(previous)))
            {
                dataChanged = false;
            }
        }
        // ADD FUNCTIONALITY TO SWITCH TO ANOTHER USER USING THE CONTACT LIST TAB KEY
        // ====================================================================================================== 
        private void ContactList_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                e.IsInputKey = true;
            }
        }
        private void ContactList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (ContactList.Items.Count == 0) return;
                int current = ContactList.SelectedIndex;
                int next;
                if (current == -1)
                    next = 0;
                else
                    next = current + 1;
                if (next >= ContactList.Items.Count)
                    next = 0;
                ContactList.SelectedIndex = next;
            }
        }
        // REFRESH CONTACT LIST
        // ====================================================================================================== 
        private void RefreshList()
        {
            CleanUI();
            ContactList.Items.Clear();
            ContactList.Items.AddRange(VCardManager.ContactsList.OrderBy(c => TSNaturalSortKey(c.FullName ?? string.Empty)).ToArray());
            ContactList.UpdateHorizontalExtent();
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (ContactList.Items.Count > 0)
            {
                BottomInfoLabel.Text = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_bottom_ready"), ContactList.Items.Count.ToString());
            }
            else
            {
                BottomInfoLabel.Text = software_lang.TSReadLangs("VCardixUI", "vcui_bottom_ready_empty");
            }
        }
        // CLEAR UI
        // ====================================================================================================== 
        private void CleanUI()
        {
            autoSaveEnabled = false; // Prevent events from being triggered during UI cleanup
            textBoxSearch.Text = string.Empty;
            //
            textBoxFirstName.Text = string.Empty;
            textBoxMiddleName.Text = string.Empty;
            textBoxLastName.Text = string.Empty;
            //
            dateTimePickerBirthday.Value = DateTime.Now;
            dateTimePickerBirthday.Checked = false;
            // Reset flags (for CleanUI during new registration or post-registration cleanup)
            birthdayUserChanged = false;
            addressUserChanged = false;
            pendingStoredAddress = null;
            dataChanged = false;
            lastSelectedContactId = null;
            //
            textBoxPhoneMobile.Text = string.Empty;
            textBoxPhoneHome.Text = string.Empty;
            textBoxPhoneWork.Text = string.Empty;
            //
            textBoxEmail1.Text = string.Empty;
            textBoxEmail2.Text = string.Empty;
            textBoxEmail3.Text = string.Empty;
            //
            textBoxAddress.Text = string.Empty;
            textBoxOrganization.Text = string.Empty;
            textBoxWebsite.Text = string.Empty;
            textBoxNote.Text = string.Empty;
            //
            TSImageHelper.SetPictureBoxImage(ContactUserImage, null);
            //
            autoSaveEnabled = true;
        }
        private void ContactList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // First, automatically save any changes made to the previously selected item
            AutoSaveCurrentContact();
            if (ContactList.SelectedItem is PrefixModule c)
            {
                //

                // Save the ID of the last selected person
                lastSelectedContactId = c.Id;
                //
                autoSaveEnabled = false; // Temporarily disable auto-save while loading data
                //
                textBoxFirstName.Text = c.FirstName;
                textBoxMiddleName.Text = c.MiddleName;
                textBoxLastName.Text = c.LastName;
                //
                if (c.Birthday.HasValue && c.Birthday.Value >= dateTimePickerBirthday.MinDate && c.Birthday.Value <= dateTimePickerBirthday.MaxDate)
                {
                    dateTimePickerBirthday.Value = c.Birthday.Value;
                    dateTimePickerBirthday.Checked = true;
                }
                else
                {
                    dateTimePickerBirthday.Value = DateTime.Now;
                    dateTimePickerBirthday.Checked = false;
                }
                // Reset the flags when the current user is loaded (the user hasn't manually changed them yet)
                birthdayUserChanged = false;
                addressUserChanged = false;
                //
                textBoxPhoneMobile.Text = c.PhoneMobile;
                textBoxPhoneHome.Text = c.PhoneHome;
                textBoxPhoneWork.Text = c.PhoneWork;
                //
                textBoxEmail1.Text = c.Email1;
                textBoxEmail2.Text = c.Email2;
                textBoxEmail3.Text = c.Email3;
                //
                textBoxAddress.Text = VCardixModule.AddressForDisplay(c.Address);
                pendingStoredAddress = c.Address;
                textBoxOrganization.Text = c.Organization;
                textBoxWebsite.Text = c.Website;
                textBoxNote.Text = c.Note;
                //
                TSImageHelper.SetPictureBoxImage(ContactUserImage, c.PhotoImage);
                //
                dataChanged = false;
                autoSaveEnabled = true; // Re-enable autoSave
            }
            else
            {
                lastSelectedContactId = null;
                TSImageHelper.SetPictureBoxImage(ContactUserImage, null);
            }
        }
        // ADD NEW PERSON
        // ====================================================================================================== 
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (!string.IsNullOrEmpty(textBoxFirstName.Text.Trim()))
            {
                try
                {
                    var contact = GetContactFromInputs();
                    // Add creates a new identity even if another contact is selected.
                    contact.Id = Guid.NewGuid();
                    VCardManager.AddContact(contact);
                }
                catch (Exception ex)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, VCardixModule.LocalizeInputError(ex, software_lang));
                    return;
                }
                RefreshList();
                CleanUI();
                save_status = false;
                dataChanged = false;
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("VCardixUI", "vcui_new_person_add_success"));
            }
            else
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_new_person_add_warning"));
            }
        }
        // UPDATE PERSON
        // ====================================================================================================== 
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (ContactList.SelectedItem is PrefixModule selected)
            {
                DialogResult update_warning = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_update_person_query"), selected.FullName));
                if (update_warning == DialogResult.Yes)
                {
                    if (VCardManager.UpdateContact(selected.Id, GetContactFromInputs()))
                    {
                        RefreshList();
                        CleanUI();
                        save_status = false;
                        dataChanged = false;
                        TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("VCardixUI", "vcui_update_person_success"));
                    }
                    else
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_person_not_found"));
                    }
                }
            }
            else
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_update_person_process_warning"));
            }
        }
        // DELETE PERSON
        // ====================================================================================================== 
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (ContactList.SelectedItem is PrefixModule selected)
            {
                var delete_warning = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_delete_person_query"), selected.FullName));
                if (delete_warning == DialogResult.Yes)
                {
                    try
                    {
                        VCardManager.DeleteContact(selected.Id);
                        RefreshList();
                        CleanUI();
                        save_status = false;
                        dataChanged = false;
                        TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("VCardixUI", "vcui_delete_person_success"));
                    }
                    catch (Exception ex)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_delete_failed"), "\n\n", VCardixModule.LocalizeInputError(ex, software_lang)));
                    }
                }
            }
            else
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_delete_person_process_warning"));
            }
        }
        // ADD PERSON IMAGE
        // ====================================================================================================== 
        private void ContactUserImage_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right && e.Button != MouseButtons.Left) { return; }
            //
            cxImageSelectToolStripMenuItem.Enabled = ContactList.SelectedItem is PrefixModule;
            bool hasImage = ContactUserImage.Image != null;
            cxViewImageToolStripMenuItem.Enabled = hasImage;
            cxRemoveImageToolStripMenuItem.Enabled = hasImage;
            cxSaveImageToolStripMenuItem.Enabled = hasImage;
            //
            CXImageMenu.Show(ContactUserImage, e.Location);
        }
        private void CxImageSelectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            bool imageSelectMode = false;
            if (ContactUserImage.Image != null)
            {
                DialogResult image_change_query = TS_MessageBoxEngine.TS_MessageBox(this, 5, software_lang.TSReadLangs("VCardixUI", "vcui_image_change_info"));
                if (image_change_query == DialogResult.Yes)
                {
                    imageSelectMode = true;
                }
            }
            else
            {
                imageSelectMode = true;
            }
            if (imageSelectMode)
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_select_image"), Application.ProductName);
                    ofd.Filter = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_image_filter"), "|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff");
                    ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    ofd.RestoreDirectory = true;
                    ofd.CheckFileExists = true;
                    ofd.Multiselect = false;
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        AddImageToSelectedContact(ofd.FileName, imageSelectMode);
                    }
                }
            }
        }
        private void CxSaveImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ContactList.SelectedItem is PrefixModule c)
            {
                using (var image = TSImageHelper.ImageFromBase64(c.PhotoBase64))
                {
                    if (image != null) SaveContentImage(image, this);
                }
            }
        }
        public static void SaveContentImage(Image imgSrc, Form owner)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_image_save_title"), Application.ProductName);
                    sfd.Filter = "PNG (*.png)|*.png|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|BMP (*.bmp)|*.bmp|TIFF (*.tiff)|*.tiff";
                    sfd.DefaultExt = "png";
                    sfd.AddExtension = true;
                    sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    sfd.FileName = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_name"), Application.ProductName, DateTime.Now.ToString("ddMMyyyy_HHmm"), Path.GetRandomFileName().Replace(".", "").Substring(0, 7));
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        string ext = Path.GetExtension(sfd.FileName).ToLower();
                        ImageFormat format = ImageFormat.Png;
                        switch (ext)
                        {
                            case ".jpg":
                            case ".jpeg":
                                format = ImageFormat.Jpeg;
                                break;
                            case ".bmp":
                                format = ImageFormat.Bmp;
                                break;
                            case ".tiff":
                                format = ImageFormat.Tiff;
                                break;
                            case ".png":
                            default:
                                format = ImageFormat.Png;
                                break;
                        }
                        VCardixModule.WriteContactFile(sfd.FileName, temp => imgSrc.Save(temp, format));
                        DialogResult ofi_location = TS_MessageBoxEngine.TS_MessageBox(owner, 5, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_image_save_success"), sfd.FileName, "\n\n"));
                        if (ofi_location == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{sfd.FileName}\"") { UseShellExecute = true });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(owner, 3, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_image_save_failed"), "\n\n", VCardixModule.LocalizeInputError(ex, software_lang)));
            }
        }
        private bool RemoveSelectedPhoto()
        {
            if (!(ContactList.SelectedItem is PrefixModule selected)) return false;
            AutoSaveCurrentContact();
            selected.ClearPhoto();
            save_status = false;
            dataChanged = false;
            TSImageHelper.SetPictureBoxImage(ContactUserImage, null);
            return true;
        }
        private void CxRemoveImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (RemoveSelectedPhoto())
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("VCardixUI", "vcui_image_remove_success"));
            }
        }
        private void AddImageToSelectedContact(string imagePath, bool imageMode)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (ContactList.Items.Count == 0)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_image_person_not_added_warning"));
                return;
            }
            if (!(ContactList.SelectedItem is PrefixModule selected))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_image_person_not_select_warning"));
                return;
            }
            try
            {
                FileInfo fi = new FileInfo(imagePath);
                if (fi.Length > VCardixModule.MaxPhotoBytes)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_image_size_limit_warning"), i_upload_size));
                    return;
                }
                string base64 = Convert.ToBase64String(VCardixModule.ReadPhotoFile(imagePath));
                var preview = TSImageHelper.ImageFromBase64(base64) ?? throw new InvalidDataException(software_lang.TSReadLangs("VCardixErrors", "vcerr_photo_invalid"));
                AutoSaveCurrentContact();
                selected.PhotoBase64 = base64;
                save_status = false;
                dataChanged = false;
                TSImageHelper.SetPictureBoxImage(ContactUserImage, preview);
                if (!imageMode)
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("VCardixUI", "vcui_image_import_success"));
                else
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("VCardixUI", "vcui_image_update_success"));
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_image_import_failed"), "\n\n", VCardixModule.LocalizeInputError(ex, software_lang)));
            }
        }
        // DYNAMIC SEARCH
        // ====================================================================================================== 
        private void TextBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (!autoSaveEnabled) return;
            try
            {
                AutoSaveCurrentContact();
                Guid? current = (ContactList.SelectedItem as PrefixModule)?.Id;
                var results = VCardManager.SearchContacts(textBoxSearch.Text.Trim()).OrderBy(c => TSNaturalSortKey(c.FullName)).ToArray();
                ContactList.BeginUpdate();
                try
                {
                    ContactList.Items.Clear();
                    ContactList.Items.AddRange(results);
                    if (current.HasValue)
                    {
                        int next = Array.FindIndex(results, c => c.Id == current.Value);
                        if (next >= 0) ContactList.SelectedIndex = next;
                    }
                }
                finally { ContactList.EndUpdate(); }
                ContactList.UpdateHorizontalExtent();
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }
        // vCARD VERSION CHANGER
        // ====================================================================================================== 
        private VCardVersion VCardVersionChanger(VCardVersion? setVersion = null)
        {
            if (setVersion.HasValue)
            {
                vcard21ToolStripMenuItem.Checked = (setVersion.Value == VCardVersion.V21);
                vcard30ToolStripMenuItem.Checked = (setVersion.Value == VCardVersion.V30);
                vcard40ToolStripMenuItem.Checked = (setVersion.Value == VCardVersion.V40);
                return setVersion.Value;
            }
            else
            {
                if (vcard21ToolStripMenuItem.Checked) return VCardVersion.V21;
                if (vcard30ToolStripMenuItem.Checked) return VCardVersion.V30;
                if (vcard40ToolStripMenuItem.Checked) return VCardVersion.V40;
                return VCardVersion.V30;
            }
        }
        // HEADER vCARD VERSION CHANGER
        // ====================================================================================================== 
        private void Vcard21ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VCardManager.CurrentVersion = VCardVersion.V21;
            UpdateMenuChecks(vcard21ToolStripMenuItem);
        }
        private void Vcard30ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VCardManager.CurrentVersion = VCardVersion.V30;
            UpdateMenuChecks(vcard30ToolStripMenuItem);
        }
        private void Vcard40ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            DialogResult vcard_40_warning = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_40_change_warning"), "\n\n"));
            if (vcard_40_warning == DialogResult.Yes)
            {
                VCardManager.CurrentVersion = VCardVersion.V40;
                UpdateMenuChecks(vcard40ToolStripMenuItem);
            }
        }
        private void UpdateMenuChecks(ToolStripMenuItem selectedItem)
        {
            vcard21ToolStripMenuItem.Checked = false;
            vcard30ToolStripMenuItem.Checked = false;
            vcard40ToolStripMenuItem.Checked = false;
            selectedItem.Checked = true;
        }
        // SORTING MODE CHANGER
        // ====================================================================================================== 
        private void SortingFullNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateSortringMenuChecks(sortingFullNameToolStripMenuItem);
            RefreshContactList("FullName", c => c.FullName);
        }
        private void SortingFirstNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateSortringMenuChecks(sortingFirstNameToolStripMenuItem);
            RefreshContactList("FirstName", c => c.FirstName);
        }
        private void SortingLastNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateSortringMenuChecks(sortingLastNameToolStripMenuItem);
            RefreshContactList("LastName", c => c.LastName);
        }
        private void SortingPhoneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateSortringMenuChecks(sortingPhoneToolStripMenuItem);
            RefreshContactList("PhoneMobile", c => c.PhoneMobile);
        }
        private void RefreshContactList(string displayMember, Func<PrefixModule, string> orderBySelector)
        {
            AutoSaveCurrentContact();
            var selectedContact = ContactList.SelectedItem as PrefixModule;
            Guid? selectedId = selectedContact?.Id;
            var sortedItems = VCardManager.ContactsList.OrderBy(c => TSNaturalSortKey(orderBySelector(c))).ToList();
            foreach (var contact in sortedItems)
            {
                contact.CurrentDisplayMember = displayMember;
            }
            ContactList.BeginUpdate();
            ContactList.Items.Clear();
            ContactList.Items.AddRange(sortedItems.ToArray());
            if (selectedId.HasValue)
            {
                for (int i = 0; i < ContactList.Items.Count; i++)
                {
                    if (((PrefixModule)ContactList.Items[i]).Id == selectedId.Value)
                    {
                        ContactList.SelectedIndex = i;
                        break;
                    }
                }
            }
            ContactList.EndUpdate();
            ContactList.UpdateHorizontalExtent();
        }
        private void UpdateSortringMenuChecks(ToolStripMenuItem selectedItem)
        {
            sortingFullNameToolStripMenuItem.Checked = false;
            sortingFirstNameToolStripMenuItem.Checked = false;
            sortingLastNameToolStripMenuItem.Checked = false;
            sortingPhoneToolStripMenuItem.Checked = false;
            selectedItem.Checked = true;
        }
        // IMPORT FILE & DRAG AND DROP
        // ====================================================================================================== 
        private void VCardix_DragEnter(object sender, DragEventArgs e)
        {
            if (!contactFileOperationInProgress && !saveOnCloseInProgress && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }
        private async void VCardix_DragDrop(object sender, DragEventArgs e)
        {
            if (contactFileOperationInProgress || saveOnCloseInProgress) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            string[] drop_files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (drop_files.Length == 0) return;
            if (drop_files.Length > 1)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_single_file_warning"));
                return;
            }
            string drop_file = drop_files[0];
            string ext = Path.GetExtension(drop_file).ToLower();
            string[] imageExtensions = { ".bmp", ".jpg", ".jpeg", ".png", ".tif", ".tiff" };
            try
            {
                if (imageExtensions.Contains(ext))
                {
                    if (ContactUserImage.Image == null)
                    {
                        AddImageToSelectedContact(drop_file, false);
                        return;
                    }
                    else
                    {
                        DialogResult image_change_query = TS_MessageBoxEngine.TS_MessageBox(this, 5, software_lang.TSReadLangs("VCardixUI", "vcui_image_change_info"));
                        if (image_change_query == DialogResult.Yes)
                        {
                            AddImageToSelectedContact(drop_file, true);
                        }
                        return;
                    }
                }
                if (GetContactFileFormat(ext) != null)
                {
                    await ImportContactsFromFile(drop_file);
                    return;
                }
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_dad_filter"));
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_dad_failed"), "\n\n", VCardixModule.LocalizeInputError(ex, software_lang)));
            }
        }
        private static string GetContactFileFormat(string extension)
        {
            switch (extension.ToLowerInvariant())
            {
                case ".vcf": return "vcard";
                case ".csv": return "csv";
                case ".json": return "json";
                default: return null;
            }
        }
        private async Task<T> RunContactFileOperation<T>(int titleMode, Func<T> operation)
        {
            contactFileOperationInProgress = true;
            try
            {
                LoadSaveTitle(titleMode);
                Enabled = false;
                return await Task.Run(operation);
            }
            finally
            {
                contactFileOperationInProgress = false;
                Enabled = true;
                LoadSaveTitle(2);
            }
        }
        private async Task ImportContactsFromFile(string fileName)
        {
            string format = GetContactFileFormat(Path.GetExtension(fileName)) ?? throw new NotSupportedException(Path.GetExtension(fileName));
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            bool mergeMode = false;
            if (VCardManager.ContactsList.Count > 0)
            {
                var warning = TS_MessageBoxEngine.TS_MessageBox(this, 10, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_import_warning_merge"), "\n\n", "\n\n", "\n\n"));
                if (warning != DialogResult.Yes && warning != DialogResult.No) return;
                mergeMode = warning == DialogResult.No;
            }
            else if (!save_status)
            {
                var warning = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_import_warning"), "\n\n"));
                if (warning != DialogResult.Yes) return;
            }

            AutoSaveCurrentContact();
            int skippedCount = await RunContactFileOperation(0, () =>
            {
                switch (format)
                {
                    case "vcard":
                        if (mergeMode) return VCardManager.MergeLoadVcf(fileName);
                        VCardManager.LoadVcf(fileName);
                        break;
                    case "csv":
                        if (mergeMode) return VCardManager.MergeLoadCsv(fileName);
                        VCardManager.LoadCsv(fileName);
                        break;
                    case "json":
                        if (mergeMode) return VCardManager.MergeLoadJson(fileName);
                        VCardManager.LoadJson(fileName);
                        break;
                }
                return 0;
            });
            // The merged list has not been written to any file.
            save_status = !mergeMode;
            if (!mergeMode && format != "csv") VCardVersionChanger(VCardManager.CurrentVersion);
            RefreshList();
            string action = mergeMode ? "merge" : "import";
            string msg = software_lang.TSReadLangs("VCardixUI", $"vcui_{format}_{action}_success");
            if (mergeMode && skippedCount > 0)
                msg = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_merge_skipped"), msg, skippedCount);
            TS_MessageBoxEngine.TS_MessageBox(this, 1, msg);
        }
        // IMPORT HEADER BTN CLICK
        // ======================================================================================================
        private async void ImportFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (contactFileOperationInProgress || saveOnCloseInProgress) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            try
            {
                using (var dlg = new OpenFileDialog())
                {
                    dlg.Title = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_select_file"), Application.ProductName);
                    dlg.Filter = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_select_filter"), "(*.vcf;*.csv;*.json)|*.vcf;*.csv;*.json");
                    dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    dlg.RestoreDirectory = true;
                    dlg.CheckFileExists = true;
                    dlg.Multiselect = false;
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                        await ImportContactsFromFile(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_select_failed"), "\n\n", VCardixModule.LocalizeInputError(ex, software_lang)));
            }
        }
        // EXPORT FILE
        // ======================================================================================================
        private async Task<bool> SaveContactsToFile()
        {
            if (dataChanged && !lastSelectedContactId.HasValue)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, new TSGetLangs(lang_path).TSReadLangs("VCardixErrors", "vcerr_draft_pending"));
                return false;
            }
            AutoSaveCurrentContact();
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            if (VCardManager.ContactsList.Count == 0)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixUI", "vcui_export_warning"));
                return false;
            }

            string fileName;
            string format;
            bool csvLoss = false, spreadsheetSafe = false;
            try
            {
                using (var dlg = new SaveFileDialog())
                {
                    dlg.FileName = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_name"), Application.ProductName, DateTime.Now.ToString("ddMMyyyy_HHmm"), Path.GetRandomFileName().Replace(".", "").Substring(0, 7));
                    dlg.Title = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_file"), Application.ProductName);
                    dlg.Filter = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_filter"), "(*.vcf)|*.vcf|", "(*.csv)|*.csv|", "(*.json)|*.json");
                    dlg.DefaultExt = "vcf";
                    dlg.RestoreDirectory = true;
                    dlg.OverwritePrompt = true;
                    dlg.AddExtension = true;
                    dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    if (dlg.ShowDialog(this) != DialogResult.OK) return false;
                    fileName = dlg.FileName;
                }

                string extension = Path.GetExtension(fileName);
                format = GetContactFileFormat(extension) ?? throw new NotSupportedException(extension);
                if (format == "csv")
                {
                    csvLoss = VCardManager.CsvMayLoseData();
                    if (csvLoss)
                    {
                        string warning = software_lang.TSReadLangs("VCardixErrors", "vcerr_csv_loss");
                        if (saveOnCloseInProgress)
                        {
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, warning);
                            return false;
                        }
                        if (TS_MessageBoxEngine.TS_MessageBox(this, 5, warning) != DialogResult.Yes) return false;
                    }
                    if (VCardManager.CsvHasSpreadsheetValues())
                    {
                        var choice = TS_MessageBoxEngine.TS_MessageBox(this, 10, software_lang.TSReadLangs("VCardixErrors", "vcerr_csv_formula"));
                        if (choice != DialogResult.Yes && choice != DialogResult.No) return false;
                        spreadsheetSafe = choice == DialogResult.No;
                        if (spreadsheetSafe && saveOnCloseInProgress)
                        {
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("VCardixErrors", "vcerr_csv_loss"));
                            return false;
                        }
                    }
                }
                if (format == "vcard")
                {
                    var version = VCardVersionChanger();
                    if (version == VCardVersion.V40)
                    {
                        var warning = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_40_warning"), "\n\n"));
                        if (warning != DialogResult.Yes) return false;
                    }
                    VCardManager.CurrentVersion = version;
                }

                AutoSaveCurrentContact();
                await RunContactFileOperation(1, () =>
                {
                    switch (format)
                    {
                        case "vcard": VCardManager.UnnamedContactLabel = software_lang.TSReadLangs("VCardixErrors", "vcerr_unnamed_contact"); VCardManager.SaveVcf(fileName); break;
                        case "csv": VCardManager.SaveCsv(fileName, false, spreadsheetSafe); break;
                        case "json": VCardManager.SaveJson(fileName); break;
                    }
                    return true;
                });
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_export_failed"), "\n\n", VCardixModule.LocalizeInputError(ex, software_lang)));
                return false;
            }

            save_status = !(format == "csv" && (csvLoss || spreadsheetSafe));
            var openLocation = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("VCardixUI", $"vcui_{format}_export_success"), fileName, "\n\n"));
            if (openLocation == DialogResult.Yes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{fileName}\"") { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    // The export is already on disk even if Explorer fails to open it.
                    Debug.WriteLine(ex); TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("VCardixErrors", "vcerr_open_location"));
                }
            }
            return true;
        }
        private async void ExportFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (contactFileOperationInProgress || saveOnCloseInProgress) return;
            await SaveContactsToFile();
        }
        // LOAD & SAVE TITLE CHANGER
        // ====================================================================================================== 
        private void LoadSaveTitle(int mode)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            string main_title = TS_VersionEngine.TS_SoftwareVersion(0);
            if (mode == 0)
            {
                Text = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_load"), main_title);
            }
            else if (mode == 1)
            {
                Text = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_save"), main_title);
            }
            else if (mode == 2)
            {
                Text = main_title;
            }
        }
        // THEME MODE
        // ======================================================================================================
        private ToolStripMenuItem selected_theme = null;
        private void Select_theme_active(object target_theme)
        {
            if (target_theme == null)
                return;
            ToolStripMenuItem clicked_theme = (ToolStripMenuItem)target_theme;
            if (selected_theme == clicked_theme)
                return;
            Select_theme_deactive();
            selected_theme = clicked_theme;
            selected_theme.Checked = true;
        }
        private void Select_theme_deactive()
        {
            foreach (ToolStripMenuItem theme in themeToolStripMenuItem.DropDownItems)
            {
                theme.Checked = false;
            }
        }
        // THEME SWAP
        // ======================================================================================================
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme()
        {
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts)
        {
            // SAVE CURRENT THEME
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }
            catch (Exception) { }
        }
        // THEME ENGINE
        // ======================================================================================================
        private void Theme_engine(int ts)
        {
            try
            {
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1)
                {
                    // FILE
                    TSImageRenderer(fileToolStripMenuItem, Resources.tm_file_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(importFileToolStripMenuItem, Resources.tm_import_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(exportFileToolStripMenuItem, Resources.tm_export_light, 0, ContentAlignment.MiddleCenter);
                    // VCARD VERSION
                    TSImageRenderer(vCardVersionToolStripMenuItem, Resources.tm_vcard_light, 0, ContentAlignment.MiddleCenter);
                    // SORTING MODE
                    TSImageRenderer(sortingModeToolStripMenuItem, Resources.tm_sorting_mode_light, 0, ContentAlignment.MiddleCenter);
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnAdd, Resources.ct_add_light, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnUpdate, Resources.ct_update_light, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnDelete, Resources.ct_delete_light, 18, ContentAlignment.MiddleLeft);
                    //
                    TSImageRenderer(BtnOpenAdressWindow, Resources.ct_adress_window_light, 13, ContentAlignment.MiddleCenter);
                    // PHOTO MODE
                    TSImageRenderer(cxImageSelectToolStripMenuItem, Resources.ct_select_image_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(cxViewImageToolStripMenuItem, Resources.ct_show_image_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(cxSaveImageToolStripMenuItem, Resources.ct_save_image_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(cxRemoveImageToolStripMenuItem, Resources.ct_delete_image_light, 0, ContentAlignment.MiddleCenter);
                }
                else if (theme == 0)
                {
                    // FILE
                    TSImageRenderer(fileToolStripMenuItem, Resources.tm_file_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(importFileToolStripMenuItem, Resources.tm_import_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(exportFileToolStripMenuItem, Resources.tm_export_dark, 0, ContentAlignment.MiddleCenter);
                    // VCARD VERSION
                    TSImageRenderer(vCardVersionToolStripMenuItem, Resources.tm_vcard_dark, 0, ContentAlignment.MiddleCenter);
                    // SORTING MODE
                    TSImageRenderer(sortingModeToolStripMenuItem, Resources.tm_sorting_mode_dark, 0, ContentAlignment.MiddleCenter);
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnAdd, Resources.ct_add_dark, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnUpdate, Resources.ct_update_dark, 18, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnDelete, Resources.ct_delete_dark, 18, ContentAlignment.MiddleLeft);
                    //
                    TSImageRenderer(BtnOpenAdressWindow, Resources.ct_adress_window_dark, 13, ContentAlignment.MiddleCenter);
                    // PHOTO MODE
                    TSImageRenderer(cxImageSelectToolStripMenuItem, Resources.ct_select_image_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(cxViewImageToolStripMenuItem, Resources.ct_show_image_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(cxSaveImageToolStripMenuItem, Resources.ct_save_image_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(cxRemoveImageToolStripMenuItem, Resources.ct_delete_image_dark, 0, ContentAlignment.MiddleCenter);
                }
                // HEADER
                header_colors[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                header_colors[1] = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                header_colors[2] = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                HeaderMenu.Renderer = new HeaderMenuColors();
                CXImageMenu.Renderer = new HeaderMenuColors();
                // TOOLTIP
                MainToolTip.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                MainToolTip.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // HEADER MENU
                // ===========================================
                var bg = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                var fg = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HeaderMenu.ForeColor = fg;
                HeaderMenu.BackColor = bg;
                SetMenuStripColors(HeaderMenu, bg, fg);
                SetContextMenuColors(CXImageMenu, bg, fg);
                // UI
                BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                lblSearch.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                //
                ContactList.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                ContactList.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                ContactList.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                ContactList.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                var combinedBtnsControls = BackPanel.Controls.Cast<Control>().Concat(UIPanel.Controls.Cast<Control>());
                foreach (Control ui_controls in combinedBtnsControls)
                {
                    if (ui_controls is Button ui_btn)
                    {
                        ui_btn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                        ui_btn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_btn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_btn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_btn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                    }
                    if (ui_controls is TextBox ui_textbox)
                    {
                        ui_textbox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                        ui_textbox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                    }
                    if (ui_controls is Label ui_label)
                    {
                        ui_label.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                    }
                }
                textBoxSearch.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                textBoxSearch.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                //
                BottomInfoLabel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                UIPanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                dateTimePickerBirthday.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                dateTimePickerBirthday.ButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                dateTimePickerBirthday.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                dateTimePickerBirthday.BorderColor = TS_ThemeEngine.ColorMode(theme, "BorderColor");
                dateTimePickerBirthday.FocusedBorderColor = TS_ThemeEngine.ColorMode(theme, "BorderColor");
                //
                ContactUserImage.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor)
        {
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor)
        {
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem subMenuItem)
                {
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        private void SetContextMenuColors(ContextMenuStrip contextMenu, Color bgColor, Color fgColor)
        {
            if (contextMenu == null) return;
            foreach (ToolStripItem item in contextMenu.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        // OTHER PAGE DYNAMIC UI
        private void OtherDynamicUI<T>(string formName, Action<T> preloader) where T : Form, new()
        {
            try
            {
                T formInstance;
                if (Application.OpenForms[formName] != null)
                {
                    formInstance = (T)Application.OpenForms[formName];
                    preloader(formInstance);
                }
                else
                {
                    formInstance = new T { Name = formName };
                }
            }
            catch (Exception) { }
        }
        private void Software_other_page_preloader()
        {
            OtherDynamicUI<VCardixAdressWindow>("vcardix_adress_window", f => f.Adress_window_preloader());
            OtherDynamicUI<VCardixImagePreview>("vcardix_image_preview", f => f.Image_preview_preloader());
            OtherDynamicUI<VCardixAbout>("vcardix_about", f => f.About_Preloader());
        }
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang)
        {
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive()
        {
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems)
            {
                disabled_lang.Checked = false;
            }
        }
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode)
            {
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode))
                {
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code)
        {
            Lang_engine(lang_type, lang_code);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }
            catch (Exception) { }
        }
        private void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                // FILE
                fileToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_file");
                importFileToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderFileContent", "header_fc_import");
                exportFileToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderFileContent", "header_fc_export");
                // VCARD VERSION
                vCardVersionToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_vcard_version");
                vcard21ToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderVCardVersion", "header_vcard_21");
                vcard30ToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderVCardVersion", "header_vcard_30");
                vcard40ToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderVCardVersion", "header_vcard_40");
                // SORTING MODE
                sortingModeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_sorting");
                sortingFullNameToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderSortingMode", "header_sm_full");
                sortingFirstNameToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderSortingMode", "header_sm_firstname");
                sortingLastNameToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderSortingMode", "header_sm_lastname");
                sortingPhoneToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderSortingMode", "header_sm_phonemobile");
                // SETTINGS
                settingsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_settings");
                // THEMES
                themeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_theme");
                lightThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_light");
                darkThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_dark");
                systemThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_system");
                // LANGS
                languageToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_language");
                arabicToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ar");
                chineseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_zh");
                englishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_en");
                dutchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_nl");
                frenchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_fr");
                germanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_de");
                hindiToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_hi");
                italianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_it");
                japaneseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ja");
                koreanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ko");
                polishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pl");
                portugueseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pt");
                russianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ru");
                spanishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_es");
                turkishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_tr");
                // STARTUP MODE
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // UPDATE
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                // CX
                cxImageSelectToolStripMenuItem.Text = software_lang.TSReadLangs("CxImageMenu", "cxim_select");
                cxViewImageToolStripMenuItem.Text = software_lang.TSReadLangs("CxImageMenu", "cxim_view");
                cxSaveImageToolStripMenuItem.Text = software_lang.TSReadLangs("CxImageMenu", "cxim_save");
                cxRemoveImageToolStripMenuItem.Text = software_lang.TSReadLangs("CxImageMenu", "cxim_remove");
                // UI
                lblSearch.Text = software_lang.TSReadLangs("VCardixUI", "vcui_search");
                BtnAdd.Text = " " + software_lang.TSReadLangs("VCardixUI", "vcui_add");
                BtnUpdate.Text = " " + software_lang.TSReadLangs("VCardixUI", "vcui_update");
                BtnDelete.Text = " " + software_lang.TSReadLangs("VCardixUI", "vcui_delete");
                // UI FORM
                lblFirstName.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_name");
                lblMiddleName.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_sec_name");
                lblLastName.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_surname");
                lblBirthday.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_birthday");
                lblPhoneCell.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_phone_cell");
                lblPhoneHome.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_phone_home");
                lblPhoneWork.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_phone_work");
                lblMail1.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_email_1");
                lblMail2.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_email_2");
                lblMail3.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_email_3");
                lblAdress.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_address");
                lblOrganization.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_organization");
                lblWebsite.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_website");
                lblNote.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_note");
                lblProfileImage.Text = software_lang.TSReadLangs("VCardixUI", "vcui_f_profile_image");
                //
                if (ContactList.Items.Count == 0)
                {
                    BottomInfoLabel.Text = software_lang.TSReadLangs("VCardixUI", "vcui_bottom_ready_empty");
                }
                else
                {
                    BottomInfoLabel.Text = string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_bottom_ready"), ContactList.Items.Count.ToString());
                }
                //
                MainToolTip.RemoveAll();
                MainToolTip.SetToolTip(textBoxSearch, software_lang.TSReadLangs("VCardixUI", "vcui_search_hover"));
                MainToolTip.SetToolTip(BtnOpenAdressWindow, software_lang.TSReadLangs("VCardixUI", "vcui_adress_window_hover"));
                MainToolTip.SetToolTip(ContactUserImage, software_lang.TSReadLangs("VCardixUI", "vcui_profile_image_hover"));
                //
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode)
        {
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems)
            {
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 0) { startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 1) { startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }
            catch (Exception) { }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = Software_update_check(1);
            }
            catch (Exception) { }
        }
        private int _tsUpdateCheckActive;

        private bool CanRunUpdateCheck() => !IsDisposed && !Disposing;

        public async Task Software_update_check(int _check_update_ui)
        {
            if (!CanRunUpdateCheck() || Interlocked.Exchange(ref _tsUpdateCheckActive, 1) != 0) return;
            try
            {
                var language = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!TSUpdaterBridge.TryVersion(Application.ProductVersion, out Version local))
                    throw new InvalidDataException();
                Version online = await TSUpdaterBridge.CheckOnlineAsync(Application.ProductName, TS_LinkSystem.github_link_lv);
                if (!CanRunUpdateCheck()) return;
                string current = TSUpdaterBridge.DisplayVersion(local);
                string latest = TSUpdaterBridge.DisplayVersion(online);
                string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                if (online > local)
                {
                    DialogResult answer = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                        string.Format(language.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", current, "\n", latest, "\n\n"), title);
                    if (answer != DialogResult.Yes || !CanRunUpdateCheck()) return;
                    var launch = await TSUpdaterBridge.LaunchAsync(Application.StartupPath, Program.updater_exe_name, Application.ProductName);
                    if (!CanRunUpdateCheck()) return;
                    switch (launch)
                    {
                        case UpdaterLaunchResult.Ready:
                            Application.Exit();
                            return;
                        case UpdaterLaunchResult.Busy:
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), title);
                            return;
                        case UpdaterLaunchResult.Missing:
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), title);
                            Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                            return;
                        case UpdaterLaunchResult.Untrusted:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_release_integrity"), title);
                            return;
                        default:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_during_operation"), title);
                            return;
                    }
                }
                if (_check_update_ui == 1)
                {
                    string result = local == online
                        ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", current)
                        : string.Format(language.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{current}");
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, result, title);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && CanRunUpdateCheck())
                {
                    var language = new TSGetLangs(lang_path);
                    string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                    string message = ex is InvalidDataException
                        ? language.TSReadLangs("TSUpdater", "tsu_error_version_invalid")
                        : (ex is HttpRequestException || ex is TaskCanceledException
                            ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n")
                            : language.TSReadLangs("TSUpdater", "tsu_error_during_operation"));
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, message, title);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _tsUpdateCheckActive, 0);
                if (!IsDisposed && !Disposing) SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled)
        {
            try
            {
                if (IsDisposed || Disposing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled));
                }
                else
                {
                    checkForUpdatesToolStripMenuItem.Enabled = enabled;
                }
            }
            catch { }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey, bool mode) where T : Form, new()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (Application.OpenForms[formName] == null)
                {
                    var tool = new T { Name = formName };
                    if (mode) { using (tool) tool.ShowDialog(this); } else tool.Show();
                }
                else
                {
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized)
                    {
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message;
                    public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("VCardixOther", langKey));
                    if (formName == "vcardix_about")
                    {
                        public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    }
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }
            catch (Exception) { }
        }
        // OPEN ADDRESS WINDOW
        // ======================================================================================================
        private void BtnOpenAdressWindow_Click(object sender, EventArgs e)
        {
            Guid? target = (ContactList.SelectedItem as PrefixModule)?.Id;
            string address = pendingStoredAddress ?? (addressUserChanged ? VCardixModule.AddressForStorage(textBoxAddress.Text) :
                (ContactList.SelectedItem as PrefixModule)?.Address ?? "");
            using (var window = new VCardixAdressWindow { Name = "vcardix_adress_window", InitialAddress = address })
            {
                if (window.ShowDialog(this) == DialogResult.OK &&
                    target == (ContactList.SelectedItem as PrefixModule)?.Id)
                {
                    textBoxAddress.Text = VCardixModule.AddressForDisplay(window.ResultAddress);
                    pendingStoredAddress = window.ResultAddress;
                    addressUserChanged = true;
                    OnDataChanged();
                    BtnOpenAdressWindow.Invalidate();
                }
            }
        }
        private void TextBoxAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            BtnOpenAdressWindow_Click(sender, EventArgs.Empty);
            e.Handled = true;
        }
        // IMAGE PREVIEW WINDOW
        private void CxViewImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ContactList.SelectedItem is PrefixModule selected && !string.IsNullOrEmpty(selected.PhotoBase64))
                using (var preview = new VCardixImagePreview { Name = "vcardix_image_preview", SourcePhoto = selected.PhotoBase64 })
                    preview.ShowDialog(this);
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception) { }
        }
        // ABOUT
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<VCardixAbout>("vcardix_about", "header_menu_about", false);
        }
        // EXIT
        // ======================================================================================================
        private async void VCardix_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.Cancel) return;
            if (contactFileOperationInProgress || saveOnCloseInProgress)
            {
                e.Cancel = true;
                return;
            }

            AutoSaveCurrentContact();
            if (!save_status)
            {
                // FormClosing must be cancelled synchronously, before any await.
                e.Cancel = true;
                saveOnCloseInProgress = true;
                try
                {
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    var warning = TS_MessageBoxEngine.TS_MessageBox(this, 10, string.Format(software_lang.TSReadLangs("VCardixUI", "vcui_import_warning_exit"), "\n\n"));
                    if (warning == DialogResult.No)
                    {
                        e.Cancel = false;
                    }
                    else if (warning == DialogResult.Yes && await SaveContactsToFile())
                    {
                        BeginInvoke(new Action(Close));
                    }
                }
                finally
                {
                    saveOnCloseInProgress = false;
                }
                if (e.Cancel) return;
            }
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
        }

    }
}