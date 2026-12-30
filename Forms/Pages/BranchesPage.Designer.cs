namespace Chanel_Reports.Forms.Pages
{
    partial class BranchesPage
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
            branchesHeaderPanel = new Panel();
            lblBranchesDiscriptionTitle = new Label();
            lblBranchesTitle = new Label();
            branchesToolbarPanel = new Panel();
            tblToolbar = new TableLayoutPanel();
            btnAddBranch = new Button();
            panel1 = new Panel();
            txtBranchSearch = new TextBox();
            branchesContentPanel = new Panel();
            dgvBranches = new DataGridView();
            branchesHeaderPanel.SuspendLayout();
            branchesToolbarPanel.SuspendLayout();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            branchesContentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBranches).BeginInit();
            SuspendLayout();
            // 
            // branchesHeaderPanel
            // 
            branchesHeaderPanel.Controls.Add(lblBranchesDiscriptionTitle);
            branchesHeaderPanel.Controls.Add(lblBranchesTitle);
            branchesHeaderPanel.Dock = DockStyle.Top;
            branchesHeaderPanel.Location = new Point(0, 0);
            branchesHeaderPanel.Name = "branchesHeaderPanel";
            branchesHeaderPanel.Size = new Size(717, 80);
            branchesHeaderPanel.TabIndex = 0;
            // 
            // lblBranchesDiscriptionTitle
            // 
            lblBranchesDiscriptionTitle.AutoSize = true;
            lblBranchesDiscriptionTitle.Location = new Point(577, 50);
            lblBranchesDiscriptionTitle.Name = "lblBranchesDiscriptionTitle";
            lblBranchesDiscriptionTitle.Size = new Size(140, 18);
            lblBranchesDiscriptionTitle.TabIndex = 1;
            lblBranchesDiscriptionTitle.Text = "مدیریت شعبه‌ها و مراکز تولید";
            // 
            // lblBranchesTitle
            // 
            lblBranchesTitle.AutoSize = true;
            lblBranchesTitle.Location = new Point(577, 17);
            lblBranchesTitle.Name = "lblBranchesTitle";
            lblBranchesTitle.Size = new Size(140, 18);
            lblBranchesTitle.TabIndex = 0;
            lblBranchesTitle.Text = "مدیریت شعبه‌ها و مراکز تولید";
            // 
            // branchesToolbarPanel
            // 
            branchesToolbarPanel.Controls.Add(tblToolbar);
            branchesToolbarPanel.Dock = DockStyle.Top;
            branchesToolbarPanel.Location = new Point(0, 80);
            branchesToolbarPanel.Name = "branchesToolbarPanel";
            branchesToolbarPanel.Size = new Size(717, 65);
            branchesToolbarPanel.TabIndex = 1;
            // 
            // tblToolbar
            // 
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(btnAddBranch, 0, 0);
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(717, 65);
            tblToolbar.TabIndex = 1;
            // 
            // btnAddBranch
            // 
            btnAddBranch.Location = new Point(639, 3);
            btnAddBranch.Name = "btnAddBranch";
            btnAddBranch.Size = new Size(75, 23);
            btnAddBranch.TabIndex = 0;
            btnAddBranch.Text = "افزودن شعبه";
            btnAddBranch.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtBranchSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(425, 59);
            panel1.TabIndex = 4;
            // 
            // txtBranchSearch
            // 
            txtBranchSearch.Location = new Point(42, 30);
            txtBranchSearch.Name = "txtBranchSearch";
            txtBranchSearch.Size = new Size(153, 26);
            txtBranchSearch.TabIndex = 1;
            // 
            // branchesContentPanel
            // 
            branchesContentPanel.Controls.Add(dgvBranches);
            branchesContentPanel.Dock = DockStyle.Fill;
            branchesContentPanel.Location = new Point(0, 145);
            branchesContentPanel.Name = "branchesContentPanel";
            branchesContentPanel.Size = new Size(717, 375);
            branchesContentPanel.TabIndex = 2;
            // 
            // dgvBranches
            // 
            dgvBranches.AllowUserToAddRows = false;
            dgvBranches.AllowUserToDeleteRows = false;
            dgvBranches.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBranches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBranches.Location = new Point(45, 109);
            dgvBranches.MultiSelect = false;
            dgvBranches.Name = "dgvBranches";
            dgvBranches.ReadOnly = true;
            dgvBranches.RowHeadersVisible = false;
            dgvBranches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBranches.Size = new Size(448, 230);
            dgvBranches.TabIndex = 0;
            // 
            // BranchesPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(branchesContentPanel);
            Controls.Add(branchesToolbarPanel);
            Controls.Add(branchesHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "BranchesPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(717, 520);
            branchesHeaderPanel.ResumeLayout(false);
            branchesHeaderPanel.PerformLayout();
            branchesToolbarPanel.ResumeLayout(false);
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            branchesContentPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBranches).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel branchesHeaderPanel;
        private Panel branchesToolbarPanel;
        private Panel branchesContentPanel;
        private Label lblBranchesTitle;
        private DataGridView dgvBranches;
        private Button btnAddBranch;
        private TextBox txtBranchSearch;
        private Label lblBranchesDiscriptionTitle;
        private TableLayoutPanel tblToolbar;
        private Panel panel1;
    }
}
