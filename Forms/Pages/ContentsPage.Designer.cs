namespace Chanel_Reports.Forms.Pages
{
    partial class ContentsPage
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
            contentsHeaderPanel = new Panel();
            lblContentsPageDescription = new Label();
            lblContentsPageTitle = new Label();
            dgvContents = new DataGridView();
            contentsToolbar = new Panel();
            tblToolbar = new TableLayoutPanel();
            btnAddContent = new Button();
            panel1 = new Panel();
            btnOpenFolder = new Button();
            txtContentSearch = new TextBox();
            contentsHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContents).BeginInit();
            contentsToolbar.SuspendLayout();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // contentsHeaderPanel
            // 
            contentsHeaderPanel.BackColor = Color.White;
            contentsHeaderPanel.Controls.Add(lblContentsPageDescription);
            contentsHeaderPanel.Controls.Add(lblContentsPageTitle);
            contentsHeaderPanel.Dock = DockStyle.Top;
            contentsHeaderPanel.Location = new Point(0, 0);
            contentsHeaderPanel.Name = "contentsHeaderPanel";
            contentsHeaderPanel.Size = new Size(703, 75);
            contentsHeaderPanel.TabIndex = 0;
            // 
            // lblContentsPageDescription
            // 
            lblContentsPageDescription.Anchor = AnchorStyles.Right;
            lblContentsPageDescription.AutoSize = true;
            lblContentsPageDescription.Font = new Font("B Yekan", 9F);
            lblContentsPageDescription.ForeColor = Color.FromArgb(120, 132, 150);
            lblContentsPageDescription.Location = new Point(553, 54);
            lblContentsPageDescription.Name = "lblContentsPageDescription";
            lblContentsPageDescription.Size = new Size(150, 18);
            lblContentsPageDescription.TabIndex = 1;
            lblContentsPageDescription.Text = "ثبت، مشاهده و مدیریت محتواها";
            lblContentsPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContentsPageTitle
            // 
            lblContentsPageTitle.Anchor = AnchorStyles.Right;
            lblContentsPageTitle.AutoSize = true;
            lblContentsPageTitle.Font = new Font("B Yekan", 13F);
            lblContentsPageTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentsPageTitle.Location = new Point(600, 12);
            lblContentsPageTitle.Name = "lblContentsPageTitle";
            lblContentsPageTitle.Size = new Size(103, 27);
            lblContentsPageTitle.TabIndex = 0;
            lblContentsPageTitle.Text = "مدیریت محتوا";
            lblContentsPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvContents
            // 
            dgvContents.AllowUserToAddRows = false;
            dgvContents.AllowUserToDeleteRows = false;
            dgvContents.AllowUserToResizeRows = false;
            dgvContents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContents.BackgroundColor = Color.White;
            dgvContents.BorderStyle = BorderStyle.None;
            dgvContents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContents.Location = new Point(70, 206);
            dgvContents.MultiSelect = false;
            dgvContents.Name = "dgvContents";
            dgvContents.ReadOnly = true;
            dgvContents.RowHeadersVisible = false;
            dgvContents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContents.Size = new Size(497, 272);
            dgvContents.TabIndex = 2;
            // 
            // contentsToolbar
            // 
            contentsToolbar.Controls.Add(tblToolbar);
            contentsToolbar.Dock = DockStyle.Top;
            contentsToolbar.Location = new Point(0, 75);
            contentsToolbar.Name = "contentsToolbar";
            contentsToolbar.Size = new Size(703, 65);
            contentsToolbar.TabIndex = 3;
            // 
            // tblToolbar
            // 
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(btnAddContent, 0, 0);
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(703, 65);
            tblToolbar.TabIndex = 0;
            // 
            // btnAddContent
            // 
            btnAddContent.Anchor = AnchorStyles.None;
            btnAddContent.BackColor = Color.FromArgb(48, 105, 190);
            btnAddContent.Cursor = Cursors.Hand;
            btnAddContent.FlatStyle = FlatStyle.Flat;
            btnAddContent.ForeColor = Color.White;
            btnAddContent.Location = new Point(474, 12);
            btnAddContent.Name = "btnAddContent";
            btnAddContent.Size = new Size(178, 40);
            btnAddContent.TabIndex = 0;
            btnAddContent.Text = "ثبت محتوای جدید";
            btnAddContent.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnOpenFolder);
            panel1.Controls.Add(txtContentSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(416, 59);
            panel1.TabIndex = 4;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Anchor = AnchorStyles.None;
            btnOpenFolder.BackColor = Color.FromArgb(48, 105, 190);
            btnOpenFolder.Cursor = Cursors.Hand;
            btnOpenFolder.FlatStyle = FlatStyle.Flat;
            btnOpenFolder.ForeColor = Color.White;
            btnOpenFolder.Location = new Point(3, 17);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(115, 38);
            btnOpenFolder.TabIndex = 2;
            btnOpenFolder.Text = "نمایش پوشه";
            btnOpenFolder.UseVisualStyleBackColor = false;
            // 
            // txtContentSearch
            // 
            txtContentSearch.Location = new Point(124, 24);
            txtContentSearch.Multiline = true;
            txtContentSearch.Name = "txtContentSearch";
            txtContentSearch.Size = new Size(88, 32);
            txtContentSearch.TabIndex = 1;
            txtContentSearch.WordWrap = false;
            // 
            // ContentsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvContents);
            Controls.Add(contentsToolbar);
            Controls.Add(contentsHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ContentsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(703, 522);
            contentsHeaderPanel.ResumeLayout(false);
            contentsHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContents).EndInit();
            contentsToolbar.ResumeLayout(false);
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel contentsHeaderPanel;
        private Label lblContentsPageDescription;
        private Label lblContentsPageTitle;
        private DataGridView dgvContents;
        private Panel contentsToolbar;
        private TableLayoutPanel tblToolbar;
        private Button btnAddContent;
        private Panel panel1;
        private Button btnOpenFolder;
        private TextBox txtContentSearch;
    }
}
