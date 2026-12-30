namespace Chanel_Reports.Forms.Pages
{
    partial class SettingsPage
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
            settingsHeaderPanel = new Panel();
            lblSettingsTitle = new Label();
            settingsContentPanel = new Panel();
            pnlContent = new Panel();
            tlpContentSetting = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            btnProductionFormats = new Button();
            btnBranches = new Button();
            gbStorageSettings = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnSaveStorageSettings = new Button();
            pnlProductionRootPath = new Panel();
            txtProductionRootPath = new TextBox();
            lblProductionRootPath = new Label();
            pnlContentRootPath = new Panel();
            txtContentRootPath = new TextBox();
            lblContentRootPath = new Label();
            panel1 = new Panel();
            btnBrowseProductionRoot = new Button();
            panel2 = new Panel();
            btnBrowseContentRoot = new Button();
            gbBackup = new GroupBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            pnlBackupFolderPath = new Panel();
            txtBackupFolderPath = new TextBox();
            lblBackupFolderPath = new Label();
            btnSaveBackupFolder = new Button();
            pnlBackupandRestore = new Panel();
            btnRestoreBackup = new Button();
            btnCreateBackup = new Button();
            panel3 = new Panel();
            btnBrowseBackupFolder = new Button();
            settingsHeaderPanel.SuspendLayout();
            settingsContentPanel.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpContentSetting.SuspendLayout();
            groupBox1.SuspendLayout();
            gbStorageSettings.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlProductionRootPath.SuspendLayout();
            pnlContentRootPath.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            gbBackup.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            pnlBackupFolderPath.SuspendLayout();
            pnlBackupandRestore.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // settingsHeaderPanel
            // 
            settingsHeaderPanel.BackColor = Color.White;
            settingsHeaderPanel.Controls.Add(lblSettingsTitle);
            settingsHeaderPanel.Dock = DockStyle.Top;
            settingsHeaderPanel.Location = new Point(0, 0);
            settingsHeaderPanel.Name = "settingsHeaderPanel";
            settingsHeaderPanel.Size = new Size(737, 80);
            settingsHeaderPanel.TabIndex = 0;
            // 
            // lblSettingsTitle
            // 
            lblSettingsTitle.Location = new Point(547, 11);
            lblSettingsTitle.Name = "lblSettingsTitle";
            lblSettingsTitle.Size = new Size(148, 32);
            lblSettingsTitle.TabIndex = 0;
            lblSettingsTitle.Text = "تنظیمات نرم‌افزار";
            // 
            // settingsContentPanel
            // 
            settingsContentPanel.BackColor = Color.Gainsboro;
            settingsContentPanel.Controls.Add(pnlContent);
            settingsContentPanel.Dock = DockStyle.Fill;
            settingsContentPanel.Location = new Point(0, 80);
            settingsContentPanel.Name = "settingsContentPanel";
            settingsContentPanel.Size = new Size(737, 472);
            settingsContentPanel.TabIndex = 1;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(tlpContentSetting);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(737, 472);
            pnlContent.TabIndex = 2;
            // 
            // tlpContentSetting
            // 
            tlpContentSetting.ColumnCount = 1;
            tlpContentSetting.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContentSetting.Controls.Add(groupBox1, 0, 0);
            tlpContentSetting.Controls.Add(gbStorageSettings, 0, 1);
            tlpContentSetting.Controls.Add(gbBackup, 0, 2);
            tlpContentSetting.Dock = DockStyle.Top;
            tlpContentSetting.Location = new Point(20, 20);
            tlpContentSetting.Name = "tlpContentSetting";
            tlpContentSetting.RowCount = 3;
            tlpContentSetting.RowStyles.Add(new RowStyle(SizeType.Absolute, 98F));
            tlpContentSetting.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tlpContentSetting.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tlpContentSetting.Size = new Size(697, 432);
            tlpContentSetting.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnProductionFormats);
            groupBox1.Controls.Add(btnBranches);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(691, 92);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "افزودن و ویرایش";
            // 
            // btnProductionFormats
            // 
            btnProductionFormats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProductionFormats.Location = new Point(361, 30);
            btnProductionFormats.Name = "btnProductionFormats";
            btnProductionFormats.Size = new Size(140, 40);
            btnProductionFormats.TabIndex = 0;
            btnProductionFormats.Text = "قالب‌های تولید";
            btnProductionFormats.UseVisualStyleBackColor = true;
            // 
            // btnBranches
            // 
            btnBranches.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBranches.Location = new Point(521, 30);
            btnBranches.Name = "btnBranches";
            btnBranches.Size = new Size(140, 40);
            btnBranches.TabIndex = 0;
            btnBranches.Text = "مدیریت شعب";
            btnBranches.UseVisualStyleBackColor = true;
            // 
            // gbStorageSettings
            // 
            gbStorageSettings.Controls.Add(tableLayoutPanel1);
            gbStorageSettings.Dock = DockStyle.Fill;
            gbStorageSettings.Location = new Point(3, 101);
            gbStorageSettings.Name = "gbStorageSettings";
            gbStorageSettings.Padding = new Padding(3, 8, 3, 3);
            gbStorageSettings.Size = new Size(691, 164);
            gbStorageSettings.TabIndex = 3;
            gbStorageSettings.TabStop = false;
            gbStorageSettings.Text = "تعریف مسیر ذخیره محتوا و تولید";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutPanel1.Controls.Add(btnSaveStorageSettings, 2, 0);
            tableLayoutPanel1.Controls.Add(pnlProductionRootPath, 0, 0);
            tableLayoutPanel1.Controls.Add(pnlContentRootPath, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Controls.Add(panel2, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 27);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(685, 134);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // btnSaveStorageSettings
            // 
            btnSaveStorageSettings.Anchor = AnchorStyles.None;
            btnSaveStorageSettings.Location = new Point(10, 47);
            btnSaveStorageSettings.Name = "btnSaveStorageSettings";
            tableLayoutPanel1.SetRowSpan(btnSaveStorageSettings, 2);
            btnSaveStorageSettings.Size = new Size(140, 40);
            btnSaveStorageSettings.TabIndex = 2;
            btnSaveStorageSettings.Text = "ذخیره تنظیمات";
            btnSaveStorageSettings.UseVisualStyleBackColor = true;
            // 
            // pnlProductionRootPath
            // 
            pnlProductionRootPath.Controls.Add(txtProductionRootPath);
            pnlProductionRootPath.Controls.Add(lblProductionRootPath);
            pnlProductionRootPath.Dock = DockStyle.Fill;
            pnlProductionRootPath.Location = new Point(273, 3);
            pnlProductionRootPath.Name = "pnlProductionRootPath";
            pnlProductionRootPath.Padding = new Padding(10, 0, 10, 0);
            pnlProductionRootPath.Size = new Size(409, 61);
            pnlProductionRootPath.TabIndex = 3;
            // 
            // txtProductionRootPath
            // 
            txtProductionRootPath.Dock = DockStyle.Top;
            txtProductionRootPath.Location = new Point(10, 18);
            txtProductionRootPath.Name = "txtProductionRootPath";
            txtProductionRootPath.RightToLeft = RightToLeft.No;
            txtProductionRootPath.Size = new Size(389, 26);
            txtProductionRootPath.TabIndex = 1;
            // 
            // lblProductionRootPath
            // 
            lblProductionRootPath.AutoSize = true;
            lblProductionRootPath.Dock = DockStyle.Top;
            lblProductionRootPath.Location = new Point(10, 0);
            lblProductionRootPath.Name = "lblProductionRootPath";
            lblProductionRootPath.Size = new Size(96, 18);
            lblProductionRootPath.TabIndex = 0;
            lblProductionRootPath.Text = "مسیر اصلی تولیدات";
            // 
            // pnlContentRootPath
            // 
            pnlContentRootPath.Controls.Add(txtContentRootPath);
            pnlContentRootPath.Controls.Add(lblContentRootPath);
            pnlContentRootPath.Dock = DockStyle.Fill;
            pnlContentRootPath.Location = new Point(273, 70);
            pnlContentRootPath.Name = "pnlContentRootPath";
            pnlContentRootPath.Padding = new Padding(10, 0, 10, 0);
            pnlContentRootPath.Size = new Size(409, 61);
            pnlContentRootPath.TabIndex = 3;
            // 
            // txtContentRootPath
            // 
            txtContentRootPath.Dock = DockStyle.Top;
            txtContentRootPath.Location = new Point(10, 18);
            txtContentRootPath.Name = "txtContentRootPath";
            txtContentRootPath.RightToLeft = RightToLeft.No;
            txtContentRootPath.Size = new Size(389, 26);
            txtContentRootPath.TabIndex = 1;
            // 
            // lblContentRootPath
            // 
            lblContentRootPath.AutoSize = true;
            lblContentRootPath.Dock = DockStyle.Top;
            lblContentRootPath.Location = new Point(10, 0);
            lblContentRootPath.Name = "lblContentRootPath";
            lblContentRootPath.Size = new Size(84, 18);
            lblContentRootPath.TabIndex = 3;
            lblContentRootPath.Text = "مسیر اصلی محتوا";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnBrowseProductionRoot);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(163, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(104, 61);
            panel1.TabIndex = 4;
            // 
            // btnBrowseProductionRoot
            // 
            btnBrowseProductionRoot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnBrowseProductionRoot.Location = new Point(21, 25);
            btnBrowseProductionRoot.Name = "btnBrowseProductionRoot";
            btnBrowseProductionRoot.Size = new Size(80, 33);
            btnBrowseProductionRoot.TabIndex = 2;
            btnBrowseProductionRoot.Text = "انتخاب مسیر";
            btnBrowseProductionRoot.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnBrowseContentRoot);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(163, 70);
            panel2.Name = "panel2";
            panel2.Size = new Size(104, 61);
            panel2.TabIndex = 5;
            // 
            // btnBrowseContentRoot
            // 
            btnBrowseContentRoot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnBrowseContentRoot.Location = new Point(21, 25);
            btnBrowseContentRoot.Name = "btnBrowseContentRoot";
            btnBrowseContentRoot.Size = new Size(80, 32);
            btnBrowseContentRoot.TabIndex = 2;
            btnBrowseContentRoot.Text = "انتخاب مسیر";
            btnBrowseContentRoot.UseVisualStyleBackColor = true;
            // 
            // gbBackup
            // 
            gbBackup.Controls.Add(tableLayoutPanel3);
            gbBackup.Dock = DockStyle.Fill;
            gbBackup.Location = new Point(3, 271);
            gbBackup.Name = "gbBackup";
            gbBackup.Padding = new Padding(3, 8, 3, 3);
            gbBackup.Size = new Size(691, 164);
            gbBackup.TabIndex = 4;
            gbBackup.TabStop = false;
            gbBackup.Text = "تعریف مسیر پشتیبان گیری";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutPanel3.Controls.Add(pnlBackupFolderPath, 0, 0);
            tableLayoutPanel3.Controls.Add(btnSaveBackupFolder, 2, 0);
            tableLayoutPanel3.Controls.Add(pnlBackupandRestore, 0, 1);
            tableLayoutPanel3.Controls.Add(panel3, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 27);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(685, 134);
            tableLayoutPanel3.TabIndex = 4;
            // 
            // pnlBackupFolderPath
            // 
            pnlBackupFolderPath.Controls.Add(txtBackupFolderPath);
            pnlBackupFolderPath.Controls.Add(lblBackupFolderPath);
            pnlBackupFolderPath.Dock = DockStyle.Fill;
            pnlBackupFolderPath.Location = new Point(273, 3);
            pnlBackupFolderPath.Name = "pnlBackupFolderPath";
            pnlBackupFolderPath.Padding = new Padding(10, 0, 10, 0);
            pnlBackupFolderPath.Size = new Size(409, 61);
            pnlBackupFolderPath.TabIndex = 0;
            // 
            // txtBackupFolderPath
            // 
            txtBackupFolderPath.Dock = DockStyle.Top;
            txtBackupFolderPath.Location = new Point(10, 18);
            txtBackupFolderPath.Name = "txtBackupFolderPath";
            txtBackupFolderPath.RightToLeft = RightToLeft.No;
            txtBackupFolderPath.Size = new Size(389, 26);
            txtBackupFolderPath.TabIndex = 1;
            // 
            // lblBackupFolderPath
            // 
            lblBackupFolderPath.AutoSize = true;
            lblBackupFolderPath.Dock = DockStyle.Top;
            lblBackupFolderPath.Location = new Point(10, 0);
            lblBackupFolderPath.Name = "lblBackupFolderPath";
            lblBackupFolderPath.Size = new Size(97, 18);
            lblBackupFolderPath.TabIndex = 0;
            lblBackupFolderPath.Text = "مسیر پوشه پشتیبان";
            // 
            // btnSaveBackupFolder
            // 
            btnSaveBackupFolder.Anchor = AnchorStyles.None;
            btnSaveBackupFolder.Location = new Point(10, 13);
            btnSaveBackupFolder.Name = "btnSaveBackupFolder";
            btnSaveBackupFolder.Size = new Size(140, 40);
            btnSaveBackupFolder.TabIndex = 2;
            btnSaveBackupFolder.Text = "ذخیره مسیر پشتیبان‌گیری";
            btnSaveBackupFolder.UseVisualStyleBackColor = true;
            // 
            // pnlBackupandRestore
            // 
            pnlBackupandRestore.Controls.Add(btnRestoreBackup);
            pnlBackupandRestore.Controls.Add(btnCreateBackup);
            pnlBackupandRestore.Dock = DockStyle.Fill;
            pnlBackupandRestore.Location = new Point(273, 70);
            pnlBackupandRestore.Name = "pnlBackupandRestore";
            pnlBackupandRestore.Size = new Size(409, 61);
            pnlBackupandRestore.TabIndex = 3;
            // 
            // btnRestoreBackup
            // 
            btnRestoreBackup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRestoreBackup.Location = new Point(36, 11);
            btnRestoreBackup.Name = "btnRestoreBackup";
            btnRestoreBackup.Size = new Size(140, 40);
            btnRestoreBackup.TabIndex = 2;
            btnRestoreBackup.Text = "بازیابی پشتیبان";
            btnRestoreBackup.UseVisualStyleBackColor = true;
            // 
            // btnCreateBackup
            // 
            btnCreateBackup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateBackup.Location = new Point(230, 11);
            btnCreateBackup.Name = "btnCreateBackup";
            btnCreateBackup.Size = new Size(140, 40);
            btnCreateBackup.TabIndex = 2;
            btnCreateBackup.Text = "پشتیبان‌گیری";
            btnCreateBackup.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnBrowseBackupFolder);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(163, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(104, 61);
            panel3.TabIndex = 4;
            // 
            // btnBrowseBackupFolder
            // 
            btnBrowseBackupFolder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnBrowseBackupFolder.Location = new Point(21, 26);
            btnBrowseBackupFolder.Name = "btnBrowseBackupFolder";
            btnBrowseBackupFolder.Size = new Size(80, 29);
            btnBrowseBackupFolder.TabIndex = 2;
            btnBrowseBackupFolder.Text = "انتخاب مسیر";
            btnBrowseBackupFolder.UseVisualStyleBackColor = true;
            // 
            // SettingsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(settingsContentPanel);
            Controls.Add(settingsHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "SettingsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(737, 552);
            Resize += SettingsPage_Resize;
            settingsHeaderPanel.ResumeLayout(false);
            settingsContentPanel.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            tlpContentSetting.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            gbStorageSettings.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            pnlProductionRootPath.ResumeLayout(false);
            pnlProductionRootPath.PerformLayout();
            pnlContentRootPath.ResumeLayout(false);
            pnlContentRootPath.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            gbBackup.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            pnlBackupFolderPath.ResumeLayout(false);
            pnlBackupFolderPath.PerformLayout();
            pnlBackupandRestore.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel settingsHeaderPanel;
        private Label lblSettingsTitle;
        private Panel settingsContentPanel;
        private Button btnProductionFormats;
        private Button btnBranches;
        private TextBox txtProductionRootPath;
        private Label lblProductionRootPath;
        private Button btnBrowseProductionRoot;
        private Label lblContentRootPath;
        private Button btnBrowseContentRoot;
        private TextBox txtContentRootPath;
        private Button btnSaveStorageSettings;
        private Button btnCreateBackup;
        private Button btnSaveBackupFolder;
        private Button btnBrowseBackupFolder;
        private TextBox textBox1;
        private TextBox txtBackupFolderPath;
        private Label lblBackupFolderPath;
        private Button btnRestoreBackup;
        private Panel pnlContent;
        private GroupBox groupBox1;
        private GroupBox gbStorageSettings;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlProductionRootPath;
        private Panel pnlContentRootPath;
        private TableLayoutPanel tlpContentSetting;
        private TableLayoutPanel tableLayoutPanel3;
        private GroupBox gbBackup;
        private Panel pnlBackupFolderPath;
        private Panel pnlBackupandRestore;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
    }
}
