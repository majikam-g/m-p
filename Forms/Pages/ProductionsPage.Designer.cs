namespace Chanel_Reports.Forms.Pages
{
    partial class ProductionsPage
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvProductions = new DataGridView();
            productionToolbar = new Panel();
            tblToolbar = new TableLayoutPanel();
            btnAddProduction = new Button();
            panel1 = new Panel();
            btnOpenFolder = new Button();
            txtProductionSearch = new TextBox();
            productionsHeaderPanel = new Panel();
            lblProductionsDescription = new Label();
            lblContentsPageDescription = new Label();
            lblProductionsTitle = new Label();
            lblContentsPageTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProductions).BeginInit();
            productionToolbar.SuspendLayout();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            productionsHeaderPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProductions
            // 
            dgvProductions.AllowUserToAddRows = false;
            dgvProductions.AllowUserToDeleteRows = false;
            dgvProductions.AllowUserToResizeRows = false;
            dgvProductions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductions.BackgroundColor = Color.Gainsboro;
            dgvProductions.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("B Yekan", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvProductions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductions.Location = new Point(70, 264);
            dgvProductions.MultiSelect = false;
            dgvProductions.Name = "dgvProductions";
            dgvProductions.ReadOnly = true;
            dgvProductions.RowHeadersVisible = false;
            dgvProductions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductions.Size = new Size(497, 272);
            dgvProductions.TabIndex = 5;
            // 
            // productionToolbar
            // 
            productionToolbar.Controls.Add(tblToolbar);
            productionToolbar.Dock = DockStyle.Top;
            productionToolbar.Location = new Point(0, 75);
            productionToolbar.Name = "productionToolbar";
            productionToolbar.Size = new Size(698, 65);
            productionToolbar.TabIndex = 6;
            // 
            // tblToolbar
            // 
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(btnAddProduction, 0, 0);
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(698, 65);
            tblToolbar.TabIndex = 0;
            // 
            // btnAddProduction
            // 
            btnAddProduction.Anchor = AnchorStyles.None;
            btnAddProduction.BackColor = Color.FromArgb(48, 105, 190);
            btnAddProduction.Cursor = Cursors.Hand;
            btnAddProduction.FlatStyle = FlatStyle.Flat;
            btnAddProduction.ForeColor = Color.White;
            btnAddProduction.Location = new Point(470, 12);
            btnAddProduction.Name = "btnAddProduction";
            btnAddProduction.Size = new Size(178, 40);
            btnAddProduction.TabIndex = 0;
            btnAddProduction.Text = "ثبت تولید جدید";
            btnAddProduction.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnOpenFolder);
            panel1.Controls.Add(txtProductionSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(413, 59);
            panel1.TabIndex = 4;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Anchor = AnchorStyles.None;
            btnOpenFolder.BackColor = Color.FromArgb(48, 105, 190);
            btnOpenFolder.Cursor = Cursors.Hand;
            btnOpenFolder.FlatStyle = FlatStyle.Flat;
            btnOpenFolder.ForeColor = Color.White;
            btnOpenFolder.Location = new Point(3, 21);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(115, 38);
            btnOpenFolder.TabIndex = 2;
            btnOpenFolder.Text = "نمایش پوشه";
            btnOpenFolder.UseVisualStyleBackColor = false;
            // 
            // txtProductionSearch
            // 
            txtProductionSearch.Location = new Point(124, 24);
            txtProductionSearch.Multiline = true;
            txtProductionSearch.Name = "txtProductionSearch";
            txtProductionSearch.Size = new Size(88, 32);
            txtProductionSearch.TabIndex = 1;
            txtProductionSearch.WordWrap = false;
            // 
            // productionsHeaderPanel
            // 
            productionsHeaderPanel.BackColor = Color.White;
            productionsHeaderPanel.Controls.Add(lblProductionsDescription);
            productionsHeaderPanel.Controls.Add(lblContentsPageDescription);
            productionsHeaderPanel.Controls.Add(lblProductionsTitle);
            productionsHeaderPanel.Controls.Add(lblContentsPageTitle);
            productionsHeaderPanel.Dock = DockStyle.Top;
            productionsHeaderPanel.Location = new Point(0, 0);
            productionsHeaderPanel.Name = "productionsHeaderPanel";
            productionsHeaderPanel.Size = new Size(698, 75);
            productionsHeaderPanel.TabIndex = 4;
            // 
            // lblProductionsDescription
            // 
            lblProductionsDescription.Anchor = AnchorStyles.Right;
            lblProductionsDescription.AutoSize = true;
            lblProductionsDescription.Font = new Font("B Yekan", 9F);
            lblProductionsDescription.ForeColor = Color.FromArgb(120, 132, 150);
            lblProductionsDescription.Location = new Point(546, 54);
            lblProductionsDescription.Name = "lblProductionsDescription";
            lblProductionsDescription.Size = new Size(152, 18);
            lblProductionsDescription.TabIndex = 8;
            lblProductionsDescription.Text = "ثبت، مشاهده و مدیریت تولیدات";
            lblProductionsDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContentsPageDescription
            // 
            lblContentsPageDescription.Anchor = AnchorStyles.Right;
            lblContentsPageDescription.AutoSize = true;
            lblContentsPageDescription.Font = new Font("B Yekan", 9F);
            lblContentsPageDescription.ForeColor = Color.FromArgb(120, 132, 150);
            lblContentsPageDescription.Location = new Point(1051, 41);
            lblContentsPageDescription.Name = "lblContentsPageDescription";
            lblContentsPageDescription.Size = new Size(150, 18);
            lblContentsPageDescription.TabIndex = 1;
            lblContentsPageDescription.Text = "ثبت، مشاهده و مدیریت محتواها";
            lblContentsPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblProductionsTitle
            // 
            lblProductionsTitle.Anchor = AnchorStyles.Right;
            lblProductionsTitle.AutoSize = true;
            lblProductionsTitle.Font = new Font("B Yekan", 13F);
            lblProductionsTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblProductionsTitle.Location = new Point(576, 9);
            lblProductionsTitle.Name = "lblProductionsTitle";
            lblProductionsTitle.Size = new Size(122, 27);
            lblProductionsTitle.TabIndex = 7;
            lblProductionsTitle.Text = "مدیریت تولیدات";
            lblProductionsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContentsPageTitle
            // 
            lblContentsPageTitle.Anchor = AnchorStyles.Right;
            lblContentsPageTitle.AutoSize = true;
            lblContentsPageTitle.Font = new Font("B Yekan", 13F);
            lblContentsPageTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentsPageTitle.Location = new Point(1098, -1);
            lblContentsPageTitle.Name = "lblContentsPageTitle";
            lblContentsPageTitle.Size = new Size(103, 27);
            lblContentsPageTitle.TabIndex = 0;
            lblContentsPageTitle.Text = "مدیریت محتوا";
            lblContentsPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ProductionsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvProductions);
            Controls.Add(productionToolbar);
            Controls.Add(productionsHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ProductionsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(698, 594);
            ((System.ComponentModel.ISupportInitialize)dgvProductions).EndInit();
            productionToolbar.ResumeLayout(false);
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            productionsHeaderPanel.ResumeLayout(false);
            productionsHeaderPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvProductions;
        private Panel productionToolbar;
        private TableLayoutPanel tblToolbar;
        private Button btnAddProduction;
        private Panel panel1;
        private Button btnOpenFolder;
        private TextBox txtProductionSearch;
        private Panel productionsHeaderPanel;
        private Label lblContentsPageDescription;
        private Label lblContentsPageTitle;
        private Label lblProductionsDescription;
        private Label lblProductionsTitle;
    }
}
