namespace LiveSplit.UI.Components
{
    partial class RandomizerSettings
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            int padding = 3;
            this.chkLog = new System.Windows.Forms.CheckBox();
            this.chkArchipealgo = new System.Windows.Forms.CheckBox();
            this.textUrl = new System.Windows.Forms.TextBox();
            this.numberPort = new System.Windows.Forms.NumericUpDown();
            this.textSlot = new System.Windows.Forms.TextBox();
            this.textPassword = new System.Windows.Forms.TextBox();
            this.labela1 = new System.Windows.Forms.Label();
            this.labela2 = new System.Windows.Forms.Label();
            this.labela3 = new System.Windows.Forms.Label();
            this.labela4 = new System.Windows.Forms.Label();
            this.groupBoxArchipelago = new System.Windows.Forms.GroupBox();
            this.chkBugs = new System.Windows.Forms.CheckBox();
            this.chkVitality = new System.Windows.Forms.CheckBox();
            this.chkHardMode = new System.Windows.Forms.CheckBox();
            this.groupBoxOffline = new System.Windows.Forms.GroupBox();
            this.groupBoxRandomizer = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxFont = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFont = new System.Windows.Forms.Label();
            this.btnFont = new System.Windows.Forms.Button();
            this.chkFont = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxColor = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chkColor = new System.Windows.Forms.CheckBox();
            this.btnTextColor = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnShadowColor = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnOutlineColor = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btnColor1 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.btnColor2 = new System.Windows.Forms.Button();
            this.cmbGradientType = new System.Windows.Forms.ComboBox();
            this.groupBoxDebug = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxArchipelago.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBoxFont.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.groupBoxColor.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.groupBoxDebug.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkLog
            // 
            this.chkLog.AutoSize = true;
            this.chkLog.Location = new System.Drawing.Point(7, 3);
            this.chkLog.Name = "chkLog";
            this.chkLog.Size = new System.Drawing.Size(108, 17);
            this.chkLog.TabIndex = 2;
            this.chkLog.Text = "Log game events";
            this.chkLog.UseVisualStyleBackColor = true;
            this.chkLog.CheckedChanged += new System.EventHandler(this.chkLog_CheckedChanged);
            // 
            // chkArchipealgo
            // 
            this.chkArchipealgo.AutoSize = true;
            this.chkArchipealgo.Location = new System.Drawing.Point(13, 23);
            this.chkArchipealgo.Name = "chkArchipealgo";
            this.chkArchipealgo.Size = new System.Drawing.Size(108, 17);
            this.chkArchipealgo.TabIndex = 2;
            this.chkArchipealgo.Text = "Use Archipelago as Randomizer";
            this.chkArchipealgo.UseVisualStyleBackColor = true;
            this.chkArchipealgo.CheckedChanged += new System.EventHandler(this.chkArchipealgo_CheckedChanged);
            // 
            // labela1
            // 
            this.labela1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labela1.AutoSize = true;
            this.labela1.Location = new System.Drawing.Point(3, 26);
            this.labela1.Name = "labela1";
            this.labela1.Size = new System.Drawing.Size(75, 20);
            this.labela1.TabIndex = 48;
            this.labela1.Text = "Server Url:";
            //
            // texUrl
            // 
            this.textUrl.AllowDrop = true;
            this.textUrl.Enabled = true;
            this.textUrl.Location = new System.Drawing.Point(75, 23);
            this.textUrl.Name = "textUrl";
            this.textUrl.Size = new System.Drawing.Size(225, 20);
            this.textUrl.TabIndex = 49;
            this.textUrl.Text = "localhost";
            // 
            // labela2
            // 
            this.labela2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labela2.AutoSize = true;
            this.labela2.Location = new System.Drawing.Point(313, 26);
            this.labela2.Name = "labela2";
            this.labela2.Size = new System.Drawing.Size(50, 20);
            this.labela2.TabIndex = 50;
            this.labela2.Text = "Port:";
            //
            // numberPort
            // 
            this.numberPort.AllowDrop = true;
            this.numberPort.Enabled = true;
            this.numberPort.Location = new System.Drawing.Point(348, 23);
            this.numberPort.Name = "numberPort";
            this.numberPort.Size = new System.Drawing.Size(50, 20);
            this.numberPort.TabIndex = 51;
            this.numberPort.Maximum = 65535;
            this.numberPort.Minimum = 0;
            this.numberPort.Value = 38281;
            // 
            // labela3
            // 
            this.labela3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labela3.AutoSize = true;
            this.labela3.Location = new System.Drawing.Point(3, 54);
            this.labela3.Name = "labela3";
            this.labela3.Size = new System.Drawing.Size(50, 20);
            this.labela3.TabIndex = 52;
            this.labela3.Text = "Slot:";
            //
            // textSlot
            // 
            this.textSlot.AllowDrop = true;
            this.textSlot.Enabled = true;
            this.textSlot.Location = new System.Drawing.Point(33, 51);
            this.textSlot.Name = "textSlot";
            this.textSlot.Size = new System.Drawing.Size(100, 20);
            this.textSlot.TabIndex = 53;
            // 
            // labela4
            // 
            this.labela4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labela4.AutoSize = true;
            this.labela4.Location = new System.Drawing.Point(156, 54);
            this.labela4.Name = "labela4";
            this.labela4.Size = new System.Drawing.Size(75, 26);
            this.labela4.TabIndex = 54;
            this.labela4.Text = "Password:";
            //
            // textPassword
            // 
            this.textPassword.AllowDrop = true;
            this.textPassword.Enabled = true;
            this.textPassword.Location = new System.Drawing.Point(216, 51);
            this.textPassword.Name = "textPassword";
            this.textPassword.Size = new System.Drawing.Size(150, 20);
            this.textPassword.TabIndex = 55;
            this.textPassword.UseSystemPasswordChar = true;
            // 
            // groupBoxArchipelago
            // 
            this.groupBoxArchipelago.Controls.Add(this.labela1);
            this.groupBoxArchipelago.Controls.Add(this.textUrl);
            this.groupBoxArchipelago.Controls.Add(this.labela2);
            this.groupBoxArchipelago.Controls.Add(this.numberPort);
            this.groupBoxArchipelago.Controls.Add(this.labela3);
            this.groupBoxArchipelago.Controls.Add(this.textSlot);
            this.groupBoxArchipelago.Controls.Add(this.labela4);
            this.groupBoxArchipelago.Controls.Add(this.textPassword);
            this.groupBoxArchipelago.Location = new System.Drawing.Point(3, chkArchipealgo.Location.Y + chkArchipealgo.Size.Height + padding + padding);
            this.groupBoxArchipelago.Name = "groupBoxArchipelago";
            this.groupBoxArchipelago.Size = new System.Drawing.Size(454, 82);
            this.groupBoxArchipelago.TabIndex = 4;
            this.groupBoxArchipelago.TabStop = false;
            this.groupBoxArchipelago.Text = "Archipelago Connection";
            // 
            // chkBugs
            // 
            this.chkBugs.AutoSize = true;
            this.chkBugs.Location = new System.Drawing.Point(7, 23);
            this.chkBugs.Name = "chkBugs";
            this.chkBugs.Size = new System.Drawing.Size(108, 17);
            this.chkBugs.TabIndex = 1;
            this.chkBugs.Text = "Randomize Ivory Bugs";
            this.chkBugs.UseVisualStyleBackColor = true;
            // 
            // chkVitality
            // 
            this.chkVitality.AutoSize = true;
            this.chkVitality.Location = new System.Drawing.Point(7, 43);
            this.chkVitality.Name = "chkVitality";
            this.chkVitality.Size = new System.Drawing.Size(108, 17);
            this.chkVitality.TabIndex = 1;
            this.chkVitality.Text = "Randomize Vitality Fragments";
            this.chkVitality.UseVisualStyleBackColor = true;
            // 
            // chkHardMode
            // 
            this.chkHardMode.AutoSize = true;
            this.chkHardMode.Location = new System.Drawing.Point(237, 23);
            this.chkHardMode.Name = "chkHardMode";
            this.chkHardMode.Size = new System.Drawing.Size(108, 17);
            this.chkHardMode.TabIndex = 1;
            this.chkHardMode.Text = "Hard Mode";
            this.chkHardMode.UseVisualStyleBackColor = true;
            // 
            // groupBoxOffline
            // 
            this.groupBoxOffline.Controls.Add(this.chkBugs);
            this.groupBoxOffline.Controls.Add(this.chkVitality);
            this.groupBoxOffline.Controls.Add(this.chkHardMode);
            this.groupBoxOffline.Location = new System.Drawing.Point(3, groupBoxArchipelago.Location.Y + groupBoxArchipelago.Height + padding);
            this.groupBoxOffline.Name = "groupBoxOffline";
            this.groupBoxOffline.Size = new System.Drawing.Size(454, 66);
            this.groupBoxOffline.TabIndex = 5;
            this.groupBoxOffline.TabStop = false;
            this.groupBoxOffline.Text = "Offline Randomizer Settings";
            // 
            // groupBoxRandomizer
            // 
            this.groupBoxRandomizer.Controls.Add(this.chkArchipealgo);
            this.groupBoxRandomizer.Controls.Add(this.groupBoxArchipelago);
            this.groupBoxRandomizer.Controls.Add(this.groupBoxOffline);
            this.groupBoxRandomizer.Location = new System.Drawing.Point(3, 3);
            this.groupBoxRandomizer.Name = "groupBoxRandomizer";
            this.groupBoxRandomizer.Size = new System.Drawing.Size(460, groupBoxOffline.Location.Y + groupBoxOffline.Height + (3 * padding));
            this.groupBoxRandomizer.TabIndex = 1;
            this.groupBoxRandomizer.TabStop = false;
            this.groupBoxRandomizer.Text = "Randomizer Setup";
            // 
            // groupBoxFont
            // 
            this.groupBoxFont.Controls.Add(this.tableLayoutPanel6);
            this.groupBoxFont.Location = new System.Drawing.Point(3, 208);
            this.groupBoxFont.Name = "groupBoxFont";
            this.groupBoxFont.Size = new System.Drawing.Size(460, 76);
            this.groupBoxFont.TabIndex = 48;
            this.groupBoxFont.TabStop = false;
            this.groupBoxFont.Text = "Text Font";
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 3;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 157F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tableLayoutPanel6.Controls.Add(this.lblFont, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.btnFont, 2, 1);
            this.tableLayoutPanel6.Controls.Add(this.chkFont, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 2;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(451, 57);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // lblFont
            // 
            this.lblFont.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFont.AutoSize = true;
            this.lblFont.Location = new System.Drawing.Point(160, 37);
            this.lblFont.Name = "lblFont";
            this.lblFont.Size = new System.Drawing.Size(202, 13);
            this.lblFont.TabIndex = 4;
            this.lblFont.Text = "Font";
            // 
            // btnFont
            // 
            this.btnFont.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFont.Location = new System.Drawing.Point(368, 32);
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(80, 23);
            this.btnFont.TabIndex = 1;
            this.btnFont.Text = "Choose...";
            this.btnFont.UseVisualStyleBackColor = true;
            this.btnFont.Click += new System.EventHandler(this.btnFont_Click);
            // 
            // chkFont
            // 
            this.chkFont.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkFont.AutoSize = true;
            this.tableLayoutPanel6.SetColumnSpan(this.chkFont, 2);
            this.chkFont.Location = new System.Drawing.Point(7, 6);
            this.chkFont.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            this.chkFont.Name = "chkFont";
            this.chkFont.Size = new System.Drawing.Size(355, 17);
            this.chkFont.TabIndex = 0;
            this.chkFont.Text = "Override Layout Settings";
            this.chkFont.UseVisualStyleBackColor = true;
            this.chkFont.CheckedChanged += new System.EventHandler(this.chkFont_CheckedChanged);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Font:";
            // 
            // groupBoxColor
            // 
            this.groupBoxColor.Controls.Add(this.tableLayoutPanel1);
            this.groupBoxColor.Location = new System.Drawing.Point(3, 290);
            this.groupBoxColor.Name = "groupBoxColor";
            this.groupBoxColor.Size = new System.Drawing.Size(460, 73);
            this.groupBoxColor.TabIndex = 49;
            this.groupBoxColor.TabStop = false;
            this.groupBoxColor.Text = "Text Color";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 157F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 91F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableLayoutPanel1.Controls.Add(this.chkColor, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnTextColor, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label3, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnShadowColor, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnOutlineColor, 3, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(451, 57);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // chkColor
            // 
            this.chkColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkColor.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.chkColor, 2);
            this.chkColor.Location = new System.Drawing.Point(7, 5);
            this.chkColor.Margin = new System.Windows.Forms.Padding(7, 3, 3, 3);
            this.chkColor.Name = "chkColor";
            this.chkColor.Size = new System.Drawing.Size(238, 17);
            this.chkColor.TabIndex = 0;
            this.chkColor.Text = "Override Layout Settings";
            this.chkColor.UseVisualStyleBackColor = true;
            this.chkColor.CheckedChanged += new System.EventHandler(this.chkColor_CheckedChanged);
            // 
            // btnTextColor
            // 
            this.btnTextColor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTextColor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTextColor.Location = new System.Drawing.Point(423, 3);
            this.btnTextColor.Name = "btnTextColor";
            this.btnTextColor.Size = new System.Drawing.Size(23, 22);
            this.btnTextColor.TabIndex = 1;
            this.btnTextColor.UseVisualStyleBackColor = false;
            this.btnTextColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(251, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(166, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Inline:";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Shadow:";
            // 
            // btnShadowColor
            // 
            this.btnShadowColor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnShadowColor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnShadowColor.Location = new System.Drawing.Point(160, 31);
            this.btnShadowColor.Name = "btnShadowColor";
            this.btnShadowColor.Size = new System.Drawing.Size(23, 24);
            this.btnShadowColor.TabIndex = 12;
            this.btnShadowColor.UseVisualStyleBackColor = false;
            this.btnShadowColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(251, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(166, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Outline:";
            // 
            // btnOutlineColor
            // 
            this.btnOutlineColor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOutlineColor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOutlineColor.Location = new System.Drawing.Point(423, 31);
            this.btnOutlineColor.Name = "btnOutlineColor";
            this.btnOutlineColor.Size = new System.Drawing.Size(23, 24);
            this.btnOutlineColor.TabIndex = 1;
            this.btnOutlineColor.UseVisualStyleBackColor = false;
            this.btnOutlineColor.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.80374F));
            this.tableLayoutPanel2.Controls.Add(this.groupBoxRandomizer, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBoxDebug, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.groupBoxColor, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.groupBoxFont, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 6;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, groupBoxRandomizer.Size.Height));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 79F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(471, 500);
            this.tableLayoutPanel2.TabIndex = 50;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 161F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.tableLayoutPanel4.Controls.Add(this.btnColor1, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label11, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnColor2, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.cmbGradientType, 3, 0);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 172);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(460, 30);
            this.tableLayoutPanel4.TabIndex = 51;
            // 
            // btnColor1
            // 
            this.btnColor1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColor1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnColor1.Location = new System.Drawing.Point(164, 3);
            this.btnColor1.Name = "btnColor1";
            this.btnColor1.Size = new System.Drawing.Size(23, 24);
            this.btnColor1.TabIndex = 42;
            this.btnColor1.UseVisualStyleBackColor = false;
            this.btnColor1.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(3, 8);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(155, 13);
            this.label11.TabIndex = 40;
            this.label11.Text = "Background Color:";
            // 
            // btnColor2
            // 
            this.btnColor2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnColor2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnColor2.Location = new System.Drawing.Point(194, 3);
            this.btnColor2.Name = "btnColor2";
            this.btnColor2.Size = new System.Drawing.Size(23, 24);
            this.btnColor2.TabIndex = 41;
            this.btnColor2.UseVisualStyleBackColor = false;
            this.btnColor2.Click += new System.EventHandler(this.colorButton_Click);
            // 
            // cmbGradientType
            // 
            this.cmbGradientType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbGradientType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGradientType.FormattingEnabled = true;
            this.cmbGradientType.Items.AddRange(new object[] {
        "Plain",
        "Vertical",
        "Horizontal"});
            this.cmbGradientType.Location = new System.Drawing.Point(225, 4);
            this.cmbGradientType.Name = "cmbGradientType";
            this.cmbGradientType.Size = new System.Drawing.Size(232, 21);
            this.cmbGradientType.TabIndex = 43;
            this.cmbGradientType.SelectedIndexChanged += new System.EventHandler(this.mbGradientType_SelectedIndexChanged);
            // 
            // groupBoxDebug
            // 
            this.groupBoxDebug.Controls.Add(this.tableLayoutPanel7);
            this.groupBoxDebug.Location = new System.Drawing.Point(3, 369);
            this.groupBoxDebug.Name = "groupBoxDebug";
            this.groupBoxDebug.Size = new System.Drawing.Size(460, 46);
            this.groupBoxDebug.TabIndex = 51;
            this.groupBoxDebug.TabStop = false;
            this.groupBoxDebug.Text = "Debug options";
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 1;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tableLayoutPanel7.Controls.Add(this.chkLog, 0, 0);
            this.tableLayoutPanel7.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(451, 26);
            this.tableLayoutPanel7.TabIndex = 0;
            // 
            // MomodoraArchipelagoRandomizerSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "MomodoraRandomizerSettings";
            this.Size = tableLayoutPanel2.Size;
            this.Load += new System.EventHandler(this.MomodoraRandomizerSettings_Load);
            this.groupBoxArchipelago.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.groupBoxFont.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.groupBoxColor.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.groupBoxDebug.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxArchipelago;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.GroupBox groupBoxFont;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label lblFont;
        private System.Windows.Forms.Button btnFont;
        private System.Windows.Forms.CheckBox chkFont;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxColor;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.CheckBox chkColor;
        private System.Windows.Forms.Button btnTextColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnColor1;
        private System.Windows.Forms.Button btnColor2;
        private System.Windows.Forms.ComboBox cmbGradientType;
        private System.Windows.Forms.CheckBox chkLog;
        private System.Windows.Forms.TextBox textUrl;
        private System.Windows.Forms.NumericUpDown numberPort;
        private System.Windows.Forms.TextBox textSlot;
        private System.Windows.Forms.Label labela1;
        private System.Windows.Forms.Label labela2;
        private System.Windows.Forms.Label labela3;
        private System.Windows.Forms.Label labela4;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.Button btnShadowColor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnOutlineColor;
        private System.Windows.Forms.GroupBox groupBoxDebug;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.CheckBox chkArchipealgo;
        private System.Windows.Forms.GroupBox groupBoxOffline;
        private System.Windows.Forms.CheckBox chkBugs;
        private System.Windows.Forms.CheckBox chkVitality;
        private System.Windows.Forms.CheckBox chkHardMode;
        private System.Windows.Forms.GroupBox groupBoxRandomizer;

    }
}