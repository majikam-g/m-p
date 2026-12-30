namespace Chanel_Reports.Forms.Pages
{
    partial class BranchEditPage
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
            branchEditHeaderPanel = new Panel();
            lblEditTitle = new Label();
            branchContentPanel = new Panel();
            infoPanel = new Panel();
            tlpBranch = new TableLayoutPanel();
            pnlCancel = new Panel();
            btnCancelBranch = new Button();
            pnlBranchName = new Panel();
            txtBranchTitle = new TextBox();
            lblBranchTitle = new Label();
            pnlSave = new Panel();
            btnSaveBranch = new Button();
            chkBranchIsActive = new CheckBox();
            branchEditHeaderPanel.SuspendLayout();
            branchContentPanel.SuspendLayout();
            infoPanel.SuspendLayout();
            tlpBranch.SuspendLayout();
            pnlBranchName.SuspendLayout();
            pnlSave.SuspendLayout();
            SuspendLayout();
            // 
            // branchEditHeaderPanel
            // 
            branchEditHeaderPanel.Controls.Add(lblEditTitle);
            branchEditHeaderPanel.Dock = DockStyle.Top;
            branchEditHeaderPanel.Location = new Point(0, 0);
            branchEditHeaderPanel.Name = "branchEditHeaderPanel";
            branchEditHeaderPanel.Size = new Size(716, 80);
            branchEditHeaderPanel.TabIndex = 0;
            // 
            // lblEditTitle
            // 
            lblEditTitle.AutoSize = true;
            lblEditTitle.Location = new Point(505, 34);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(62, 18);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "عنوان صفحه";
            // 
            // branchContentPanel
            // 
            branchContentPanel.Controls.Add(infoPanel);
            branchContentPanel.Dock = DockStyle.Fill;
            branchContentPanel.Location = new Point(0, 80);
            branchContentPanel.Name = "branchContentPanel";
            branchContentPanel.Size = new Size(716, 387);
            branchContentPanel.TabIndex = 1;
            // 
            // infoPanel
            // 
            infoPanel.BackColor = Color.White;
            infoPanel.Controls.Add(tlpBranch);
            infoPanel.Dock = DockStyle.Fill;
            infoPanel.Location = new Point(0, 0);
            infoPanel.Name = "infoPanel";
            infoPanel.Padding = new Padding(20);
            infoPanel.Size = new Size(716, 387);
            infoPanel.TabIndex = 3;
            // 
            // tlpBranch
            // 
            tlpBranch.ColumnCount = 2;
            tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBranch.Controls.Add(pnlCancel, 1, 1);
            tlpBranch.Controls.Add(pnlBranchName, 0, 0);
            tlpBranch.Controls.Add(pnlSave, 0, 1);
            tlpBranch.Controls.Add(chkBranchIsActive, 1, 0);
            tlpBranch.Dock = DockStyle.Top;
            tlpBranch.Location = new Point(20, 20);
            tlpBranch.Name = "tlpBranch";
            tlpBranch.RowCount = 2;
            tlpBranch.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpBranch.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpBranch.Size = new Size(676, 202);
            tlpBranch.TabIndex = 0;
            tlpBranch.Resize += tlpBranch_Resize;
            // 
            // pnlCancel
            // 
            pnlCancel.Dock = DockStyle.Fill;
            pnlCancel.Location = new Point(3, 103);
            pnlCancel.Name = "pnlCancel";
            pnlCancel.Padding = new Padding(15, 0, 0, 0);
            pnlCancel.Size = new Size(332, 96);
            pnlCancel.TabIndex = 4;
            // 
            // btnCancelBranch
            // 
            btnCancelBranch.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelBranch.Cursor = Cursors.Hand;
            btnCancelBranch.FlatAppearance.BorderSize = 0;
            btnCancelBranch.FlatStyle = FlatStyle.Flat;
            btnCancelBranch.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelBranch.Location = new Point(3, 11);
            btnCancelBranch.Name = "btnCancelBranch";
            btnCancelBranch.Size = new Size(115, 40);
            btnCancelBranch.TabIndex = 3;
            btnCancelBranch.Text = "انصراف";
            btnCancelBranch.UseVisualStyleBackColor = false;
            // 
            // pnlBranchName
            // 
            pnlBranchName.Controls.Add(txtBranchTitle);
            pnlBranchName.Controls.Add(lblBranchTitle);
            pnlBranchName.Dock = DockStyle.Fill;
            pnlBranchName.Location = new Point(341, 3);
            pnlBranchName.Name = "pnlBranchName";
            pnlBranchName.Padding = new Padding(20, 0, 0, 0);
            pnlBranchName.Size = new Size(332, 94);
            pnlBranchName.TabIndex = 0;
            // 
            // txtBranchTitle
            // 
            txtBranchTitle.Dock = DockStyle.Top;
            txtBranchTitle.Location = new Point(20, 35);
            txtBranchTitle.Name = "txtBranchTitle";
            txtBranchTitle.Size = new Size(312, 26);
            txtBranchTitle.TabIndex = 1;
            // 
            // lblBranchTitle
            // 
            lblBranchTitle.Dock = DockStyle.Top;
            lblBranchTitle.Location = new Point(20, 0);
            lblBranchTitle.Name = "lblBranchTitle";
            lblBranchTitle.Size = new Size(312, 35);
            lblBranchTitle.TabIndex = 0;
            lblBranchTitle.Text = "نام شعبه";
            // 
            // pnlSave
            // 
            pnlSave.Controls.Add(btnCancelBranch);
            pnlSave.Controls.Add(btnSaveBranch);
            pnlSave.Dock = DockStyle.Fill;
            pnlSave.Location = new Point(341, 103);
            pnlSave.Name = "pnlSave";
            pnlSave.Padding = new Padding(0, 0, 15, 0);
            pnlSave.RightToLeft = RightToLeft.Yes;
            pnlSave.Size = new Size(332, 96);
            pnlSave.TabIndex = 3;
            // 
            // btnSaveBranch
            // 
            btnSaveBranch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveBranch.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveBranch.Cursor = Cursors.Hand;
            btnSaveBranch.FlatAppearance.BorderSize = 0;
            btnSaveBranch.FlatStyle = FlatStyle.Flat;
            btnSaveBranch.ForeColor = Color.White;
            btnSaveBranch.Location = new Point(174, 11);
            btnSaveBranch.Name = "btnSaveBranch";
            btnSaveBranch.Size = new Size(140, 40);
            btnSaveBranch.TabIndex = 2;
            btnSaveBranch.Text = "ذخیره اطلاعات";
            btnSaveBranch.UseVisualStyleBackColor = false;
            // 
            // chkBranchIsActive
            // 
            chkBranchIsActive.Anchor = AnchorStyles.Left;
            chkBranchIsActive.AutoSize = true;
            chkBranchIsActive.Checked = true;
            chkBranchIsActive.CheckState = CheckState.Checked;
            chkBranchIsActive.Location = new Point(287, 39);
            chkBranchIsActive.Name = "chkBranchIsActive";
            chkBranchIsActive.Size = new Size(48, 22);
            chkBranchIsActive.TabIndex = 2;
            chkBranchIsActive.Text = "فعال";
            chkBranchIsActive.UseVisualStyleBackColor = true;
            // 
            // BranchEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(branchContentPanel);
            Controls.Add(branchEditHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "BranchEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(716, 467);
            branchEditHeaderPanel.ResumeLayout(false);
            branchEditHeaderPanel.PerformLayout();
            branchContentPanel.ResumeLayout(false);
            infoPanel.ResumeLayout(false);
            tlpBranch.ResumeLayout(false);
            tlpBranch.PerformLayout();
            pnlBranchName.ResumeLayout(false);
            pnlBranchName.PerformLayout();
            pnlSave.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel branchEditHeaderPanel;
        private Panel branchContentPanel;
        private Button btnCancelBranch;
        private Button btnSaveBranch;
        private Label lblEditTitle;
        private CheckBox chkBranchIsActive;
        private TextBox txtBranchTitle;
        private Label lblBranchTitle;
        private Panel infoPanel;
        private TableLayoutPanel tlpBranch;
        private Panel pnlBranchName;
        private Panel pnlCancel;
        private Panel pnlSave;
    }
}
