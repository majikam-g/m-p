namespace Chanel_Reports.Forms.Pages
{
    partial class PublicationsPage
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
            lblPublicationsDescription = new Label();
            publicationsToolbar = new Panel();
            tblToolbar = new TableLayoutPanel();
            panel1 = new Panel();
            txtPublicationSearch = new TextBox();
            btnAddPublication = new Button();
            dgvPublications = new DataGridView();
            publicationsHeaderPanel = new Panel();
            lblPublicationsTitle = new Label();
            lblContentsPageDescription = new Label();
            lblContentsPageTitle = new Label();
            publicationsToolbar.SuspendLayout();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPublications).BeginInit();
            publicationsHeaderPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblPublicationsDescription
            // 
            lblPublicationsDescription.Anchor = AnchorStyles.None;
            lblPublicationsDescription.AutoSize = true;
            lblPublicationsDescription.Location = new Point(493, 54);
            lblPublicationsDescription.Margin = new Padding(0);
            lblPublicationsDescription.Name = "lblPublicationsDescription";
            lblPublicationsDescription.Size = new Size(184, 18);
            lblPublicationsDescription.TabIndex = 1;
            lblPublicationsDescription.Text = "ثبت، مشاهده و مدیریت آثار منتشرشده";
            // 
            // publicationsToolbar
            // 
            publicationsToolbar.Controls.Add(tblToolbar);
            publicationsToolbar.Dock = DockStyle.Top;
            publicationsToolbar.Location = new Point(0, 75);
            publicationsToolbar.Name = "publicationsToolbar";
            publicationsToolbar.Size = new Size(677, 65);
            publicationsToolbar.TabIndex = 1;
            // 
            // tblToolbar
            // 
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Controls.Add(btnAddPublication, 0, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(677, 65);
            tblToolbar.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtPublicationSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(401, 59);
            panel1.TabIndex = 4;
            // 
            // txtPublicationSearch
            // 
            txtPublicationSearch.Location = new Point(37, 30);
            txtPublicationSearch.Name = "txtPublicationSearch";
            txtPublicationSearch.Size = new Size(100, 26);
            txtPublicationSearch.TabIndex = 1;
            // 
            // btnAddPublication
            // 
            btnAddPublication.Location = new Point(599, 3);
            btnAddPublication.Name = "btnAddPublication";
            btnAddPublication.Size = new Size(75, 23);
            btnAddPublication.TabIndex = 0;
            btnAddPublication.Text = "انتشار جدید";
            btnAddPublication.UseVisualStyleBackColor = true;
            // 
            // dgvPublications
            // 
            dgvPublications.AllowUserToAddRows = false;
            dgvPublications.AllowUserToDeleteRows = false;
            dgvPublications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPublications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPublications.Location = new Point(115, 205);
            dgvPublications.Name = "dgvPublications";
            dgvPublications.ReadOnly = true;
            dgvPublications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPublications.Size = new Size(390, 221);
            dgvPublications.TabIndex = 2;
            // 
            // publicationsHeaderPanel
            // 
            publicationsHeaderPanel.BackColor = Color.White;
            publicationsHeaderPanel.Controls.Add(lblPublicationsTitle);
            publicationsHeaderPanel.Controls.Add(lblPublicationsDescription);
            publicationsHeaderPanel.Controls.Add(lblContentsPageDescription);
            publicationsHeaderPanel.Controls.Add(lblContentsPageTitle);
            publicationsHeaderPanel.Dock = DockStyle.Top;
            publicationsHeaderPanel.Location = new Point(0, 0);
            publicationsHeaderPanel.Name = "publicationsHeaderPanel";
            publicationsHeaderPanel.Size = new Size(677, 75);
            publicationsHeaderPanel.TabIndex = 3;
            // 
            // lblPublicationsTitle
            // 
            lblPublicationsTitle.Anchor = AnchorStyles.None;
            lblPublicationsTitle.AutoSize = true;
            lblPublicationsTitle.Font = new Font("B Yekan", 10F);
            lblPublicationsTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblPublicationsTitle.Location = new Point(589, 16);
            lblPublicationsTitle.Margin = new Padding(0);
            lblPublicationsTitle.Name = "lblPublicationsTitle";
            lblPublicationsTitle.Size = new Size(88, 21);
            lblPublicationsTitle.TabIndex = 2;
            lblPublicationsTitle.Text = "مدیریت انتشار";
            lblPublicationsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContentsPageDescription
            // 
            lblContentsPageDescription.Anchor = AnchorStyles.Right;
            lblContentsPageDescription.AutoSize = true;
            lblContentsPageDescription.Font = new Font("B Yekan", 9F);
            lblContentsPageDescription.ForeColor = Color.FromArgb(120, 132, 150);
            lblContentsPageDescription.Location = new Point(1030, 41);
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
            lblContentsPageTitle.Location = new Point(1077, -1);
            lblContentsPageTitle.Name = "lblContentsPageTitle";
            lblContentsPageTitle.Size = new Size(103, 27);
            lblContentsPageTitle.TabIndex = 0;
            lblContentsPageTitle.Text = "مدیریت محتوا";
            lblContentsPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PublicationsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvPublications);
            Controls.Add(publicationsToolbar);
            Controls.Add(publicationsHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "PublicationsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(677, 463);
            publicationsToolbar.ResumeLayout(false);
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPublications).EndInit();
            publicationsHeaderPanel.ResumeLayout(false);
            publicationsHeaderPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lblPublicationsDescription;
        private Panel publicationsToolbar;
        private Button btnAddPublication;
        private TextBox txtPublicationSearch;
        private DataGridView dgvPublications;
        private TableLayoutPanel tblToolbar;
        private Panel panel1;
        private Panel publicationsHeaderPanel;
        private Label lblContentsPageDescription;
        private Label lblContentsPageTitle;
        private Label lblPublicationsTitle;
    }
}
