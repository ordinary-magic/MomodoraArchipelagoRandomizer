using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using Momo4Randomizer.Offline;

namespace LiveSplit.UI.Components
{

    partial class RandomizerSettings : UserControl
    {
        [DefaultValue(typeof(Color), "White")]
        public Color TextColor { get; set; }

        [DefaultValue(typeof(Color), "White")]
        public Color OutlineColor { get; set; }

        [DefaultValue(typeof(Color), "Transparent")]
        public Color ShadowColor { get; set; }

        [DefaultValue(false)]
        public bool OverrideTextColor { get; set; }

        public string TextFontString => SettingsHelper.FormatFont(TextFont);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Font TextFont { get; set; }

        [DefaultValue(false)]
        public bool OverrideTextFont { get; set; }

        [DefaultValue(typeof(Color), "Transparent")]
        public Color BackgroundColor { get; set; }

        [DefaultValue(typeof(Color), "Transparent")]
        public Color BackgroundColor2 { get; set; }

        [DefaultValue(GradientType.Plain)]
        public GradientType BackgroundGradient { get; set; }

        [DefaultValue("Plain")]
        public string GradientString
        {
            get { return BackgroundGradient.ToString(); }
            set { BackgroundGradient = (GradientType)Enum.Parse(typeof(GradientType), value); }
        }

        [DefaultValue(false)]
        public bool logEnabled { get; set; }

        [DefaultValue(true)]
        public bool showLogWarning { get; set; }

        public RandomizerSettings()
        {
            InitializeComponent();
            TextFont = new Font("Segoe UI", 13, FontStyle.Regular, GraphicsUnit.Pixel);
            OverrideTextFont = false;
            TextColor = Color.FromArgb(255, 255, 255, 255);
            OutlineColor = Color.FromArgb(255, 255, 255, 255);
            ShadowColor = Color.FromArgb(0, 255, 255, 255);
            OverrideTextColor = false;
            BackgroundColor = Color.FromArgb(0, 255, 255, 255);
            BackgroundColor2 = Color.FromArgb(0, 255, 255, 255);
            BackgroundGradient = GradientType.Plain;
            logEnabled = false;
            showLogWarning = true;

            chkFont.DataBindings.Add("Checked", this, "OverrideTextFont", false, DataSourceUpdateMode.OnPropertyChanged);
            lblFont.DataBindings.Add("Text", this, "TextFontString", false, DataSourceUpdateMode.OnPropertyChanged);
            chkColor.DataBindings.Add("Checked", this, "OverrideTextColor", false, DataSourceUpdateMode.OnPropertyChanged);
            btnTextColor.DataBindings.Add("BackColor", this, "TextColor", false, DataSourceUpdateMode.OnPropertyChanged);
            btnOutlineColor.DataBindings.Add("BackColor", this, "OutlineColor", false, DataSourceUpdateMode.OnPropertyChanged);
            btnShadowColor.DataBindings.Add("BackColor", this, "ShadowColor", false, DataSourceUpdateMode.OnPropertyChanged);
            btnColor1.DataBindings.Add("BackColor", this, "BackgroundColor", false, DataSourceUpdateMode.OnPropertyChanged);
            btnColor2.DataBindings.Add("BackColor", this, "BackgroundColor2", false, DataSourceUpdateMode.OnPropertyChanged);
            cmbGradientType.DataBindings.Add("SelectedItem", this, "GradientString", false, DataSourceUpdateMode.OnPropertyChanged);
            chkLog.DataBindings.Add("Checked", this, "logEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void MomodoraRandomizerSettings_Load(object sender, EventArgs e)
        {
            chkColor_CheckedChanged(sender, e);
            chkFont_CheckedChanged(sender, e);
        }

        private void chkColor_CheckedChanged(object sender, EventArgs e)
        {
            label4.Enabled = btnOutlineColor.Enabled = label2.Enabled = btnShadowColor.Enabled = label3.Enabled = btnTextColor.Enabled = chkColor.Checked;
        }

        private void chkFont_CheckedChanged(object sender, EventArgs e)
        {
            label1.Enabled = lblFont.Enabled = btnFont.Enabled = chkFont.Checked;
        }

        private void mbGradientType_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnColor1.Visible = cmbGradientType.SelectedItem?.ToString() != "Plain";
            btnColor2.DataBindings.Clear();
            btnColor2.DataBindings.Add("BackColor", this, btnColor1.Visible ? "BackgroundColor2" : "BackgroundColor", false, DataSourceUpdateMode.OnPropertyChanged);
            GradientString = cmbGradientType.SelectedItem?.ToString() ?? "";
        }

        // Archipelago Settings
        public string GetServerAddress()
        {
            return textUrl.Text;
        }

        public int GetServerPort()
        {
            return Convert.ToInt32(Math.Round(numberPort.Value, 0));
        }

        public string GetSlot()
        {
            return textSlot.Text;
        }

        public string GetServerPassword()
        {
            return textPassword.Text;
        }

        public bool ApEnabled => chkArchipealgo.Checked;

        public OfflineSettings GetOfflineSettings() => new OfflineSettings(chkBugs.Checked, chkVitality.Checked, chkHardMode.Checked, "");

        public void SetSettings(XmlNode settings)
        {
            var element = (XmlElement)settings;
            Version version = SettingsHelper.ParseVersion(element["Version"]);

            if (version >= new Version(1, 2))
            {
                TextFont = SettingsHelper.GetFontFromElement(element["TextFont"]);
                if (version >= new Version(1, 3))
                {
                    OverrideTextFont = SettingsHelper.ParseBool(element["OverrideTextFont"]);
                }
                else
                    OverrideTextFont = !SettingsHelper.ParseBool(element["UseLayoutSettingsFont"]);
            }
            else
            {
                TextFont = new Font("Segoe UI", 13, FontStyle.Regular, GraphicsUnit.Pixel);
                OverrideTextFont = false;
            }

            TextColor = SettingsHelper.ParseColor(element["TextColor"], Color.FromArgb(255, 255, 255, 255));
            OutlineColor = SettingsHelper.ParseColor(element["OutlineColor"], Color.FromArgb(255, 255, 255, 255));
            ShadowColor = SettingsHelper.ParseColor(element["ShadowColor"], Color.FromArgb(0, 255, 255, 255));
            OverrideTextColor = SettingsHelper.ParseBool(element["OverrideTextColor"], false);
            BackgroundColor = SettingsHelper.ParseColor(element["BackgroundColor"], Color.FromArgb(0, 0, 0, 0));
            BackgroundColor2 = SettingsHelper.ParseColor(element["BackgroundColor2"], Color.FromArgb(0, 0, 0, 0));
            GradientString = SettingsHelper.ParseString(element["BackgroundGradient"], GradientType.Plain.ToString());
            logEnabled = SettingsHelper.ParseBool(element["logEnabled"], false);
            showLogWarning = SettingsHelper.ParseBool(element["showLogWarning"], true);
            textUrl.Text = SettingsHelper.ParseString(element["url"], "");
            numberPort.Value = SettingsHelper.ParseInt(element["port"], 38281);
            textSlot.Text = SettingsHelper.ParseString(element["slot"], "");
            textPassword.Text = SettingsHelper.ParseString(element["password"], "");
            chkBugs.Checked = SettingsHelper.ParseBool(element["bugs"], true);
            chkVitality.Checked = SettingsHelper.ParseBool(element["vitality"], true);
            chkHardMode.Checked = SettingsHelper.ParseBool(element["hardMode"], false);
            chkArchipealgo.Checked = SettingsHelper.ParseBool(element["useArchipelago"], true);
            UpdateModeGroupBoxes();
        }

        public XmlNode GetSettings(XmlDocument document)
        {
            var parent = document.CreateElement("Settings");
            SettingsHelper.CreateSetting(document, parent, "OverrideTextFont", OverrideTextFont);
            SettingsHelper.CreateSetting(document, parent, "OverrideTextColor", OverrideTextColor);
            SettingsHelper.CreateSetting(document, parent, "TextFont", TextFont);
            SettingsHelper.CreateSetting(document, parent, "TextColor", TextColor);
            SettingsHelper.CreateSetting(document, parent, "OutlineColor", OutlineColor);
            SettingsHelper.CreateSetting(document, parent, "ShadowColor", ShadowColor);
            SettingsHelper.CreateSetting(document, parent, "BackgroundColor", BackgroundColor);
            SettingsHelper.CreateSetting(document, parent, "BackgroundColor2", BackgroundColor2);
            SettingsHelper.CreateSetting(document, parent, "BackgroundGradient", BackgroundGradient);
            SettingsHelper.CreateSetting(document, parent, "logEnabled", logEnabled);
            SettingsHelper.CreateSetting(document, parent, "showLogWarning", showLogWarning);
            SettingsHelper.CreateSetting(document, parent, "useArchipelago", chkArchipealgo.Checked);
            SettingsHelper.CreateSetting(document, parent, "url", textUrl.Text);
            SettingsHelper.CreateSetting(document, parent, "port", numberPort.Value);
            SettingsHelper.CreateSetting(document, parent, "slot", textSlot.Text);
            SettingsHelper.CreateSetting(document, parent, "password", textPassword.Text);
            SettingsHelper.CreateSetting(document, parent, "bugs", chkBugs.Checked);
            SettingsHelper.CreateSetting(document, parent, "vitality", chkVitality.Checked);
            SettingsHelper.CreateSetting(document, parent, "hardMode", chkHardMode.Checked);
            return parent;
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            var dialog = SettingsHelper.GetFontDialog(TextFont, 7, 20);
            dialog.FontChanged += (s, ev) => TextFont = ((CustomFontDialog.FontChangedEventArgs)ev).NewFont;
            dialog.ShowDialog(this);
            lblFont.Text = TextFontString;
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            SettingsHelper.ColorButtonClick((Button)sender, this);
        }

        private void chkLog_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLog.Checked && showLogWarning)
            {
                MessageBox.Show(
                        "With this option enabled a log file will be generated upon stopping the timer.\n" +
                        "This file will be located in the \"Components\" folder inside LiveSplit with" +
                        " the name MomodoraArchipelagoRandomizer.log. Each subsequent run will overwrite this file.\n" +
                        "This file will contain important events that occur during a run but are only useful for debugging purposes.");
                showLogWarning = false;
            }
        }

        private void chkArchipealgo_CheckedChanged(object sender, EventArgs e) => UpdateModeGroupBoxes();
        private void UpdateModeGroupBoxes()
        {
            groupBoxArchipelago.Enabled = chkArchipealgo.Checked;
            groupBoxOffline.Enabled = !chkArchipealgo.Checked;
        }
    }
}