namespace Chanel_Reports.Forms.Pages
{
    partial class ProductionFormatEditPage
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
            editHeaderPanel = new Panel();
            lblEditTitle = new Label();
            lblFormatTitle = new Label();
            txtFormatTitle = new TextBox();
            lblQuantityUnit = new Label();
            cmbQuantityUnit = new ComboBox();
            chkIsActive = new CheckBox();
            btnCancelFormat = new Button();
            btnSaveFormat = new Button();
            formatInfoPanel = new Panel();
            pnlInfo = new Panel();
            tlpProductionFormat = new TableLayoutPanel();
            pnlCancel = new Panel();
            pnlSave = new Panel();
            panel1 = new Panel();
            pnlPath = new Panel();
            pnlName = new Panel();
            editHeaderPanel.SuspendLayout();
            formatInfoPanel.SuspendLayout();
            pnlInfo.SuspendLayout();
            tlpProductionFormat.SuspendLayout();
            pnlSave.SuspendLayout();
            pnlPath.SuspendLayout();
            pnlName.SuspendLayout();
            SuspendLayout();
            // 
            // editHeaderPanel
            // 
            editHeaderPanel.BackColor = Color.White;
            editHeaderPanel.Controls.Add(lblEditTitle);
            editHeaderPanel.Dock = DockStyle.Top;
            editHeaderPanel.Location = new Point(0, 0);
            editHeaderPanel.Name = "editHeaderPanel";
            editHeaderPanel.Size = new Size(783, 75);
            editHeaderPanel.TabIndex = 0;
            // 
            // lblEditTitle
            // 
            lblEditTitle.AutoSize = true;
            lblEditTitle.Location = new Point(599, 19);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(62, 18);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "عنوان صفحه";
            // 
            // lblFormatTitle
            // 
            lblFormatTitle.AutoSize = true;
            lblFormatTitle.Dock = DockStyle.Top;
            lblFormatTitle.Location = new Point(20, 0);
            lblFormatTitle.Name = "lblFormatTitle";
            lblFormatTitle.Size = new Size(57, 18);
            lblFormatTitle.TabIndex = 0;
            lblFormatTitle.Text = "عنوان قالب";
            // 
            // txtFormatTitle
            // 
            txtFormatTitle.Dock = DockStyle.Top;
            txtFormatTitle.Location = new Point(20, 18);
            txtFormatTitle.Name = "txtFormatTitle";
            txtFormatTitle.Size = new Size(345, 26);
            txtFormatTitle.TabIndex = 1;
            // 
            // lblQuantityUnit
            // 
            lblQuantityUnit.AutoSize = true;
            lblQuantityUnit.Dock = DockStyle.Top;
            lblQuantityUnit.Location = new Point(20, 0);
            lblQuantityUnit.Name = "lblQuantityUnit";
            lblQuantityUnit.Size = new Size(57, 18);
            lblQuantityUnit.TabIndex = 2;
            lblQuantityUnit.Text = "واحد مقدار";
            // 
            // cmbQuantityUnit
            // 
            cmbQuantityUnit.Dock = DockStyle.Top;
            cmbQuantityUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbQuantityUnit.FormattingEnabled = true;
            cmbQuantityUnit.Location = new Point(20, 18);
            cmbQuantityUnit.Name = "cmbQuantityUnit";
            cmbQuantityUnit.Size = new Size(345, 26);
            cmbQuantityUnit.TabIndex = 3;
            // 
            // chkIsActive
            // 
            chkIsActive.Anchor = AnchorStyles.Left;
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(321, 39);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(48, 22);
            chkIsActive.TabIndex = 4;
            chkIsActive.Text = "فعال";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnCancelFormat
            // 
            btnCancelFormat.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelFormat.Cursor = Cursors.Hand;
            btnCancelFormat.FlatAppearance.BorderSize = 0;
            btnCancelFormat.FlatStyle = FlatStyle.Flat;
            btnCancelFormat.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelFormat.Location = new Point(0, 13);
            btnCancelFormat.Name = "btnCancelFormat";
            btnCancelFormat.Size = new Size(115, 40);
            btnCancelFormat.TabIndex = 5;
            btnCancelFormat.Text = "انصراف";
            btnCancelFormat.UseVisualStyleBackColor = false;
            // 
            // btnSaveFormat
            // 
            btnSaveFormat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveFormat.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveFormat.Cursor = Cursors.Hand;
            btnSaveFormat.FlatAppearance.BorderSize = 0;
            btnSaveFormat.FlatStyle = FlatStyle.Flat;
            btnSaveFormat.ForeColor = Color.White;
            btnSaveFormat.Location = new Point(207, 13);
            btnSaveFormat.Name = "btnSaveFormat";
            btnSaveFormat.Size = new Size(140, 40);
            btnSaveFormat.TabIndex = 4;
            btnSaveFormat.Text = "ذخیره اطلاعات";
            btnSaveFormat.UseVisualStyleBackColor = false;
            // 
            // formatInfoPanel
            // 
            formatInfoPanel.BackColor = Color.Gainsboro;
            formatInfoPanel.Controls.Add(pnlInfo);
            formatInfoPanel.Dock = DockStyle.Fill;
            formatInfoPanel.Location = new Point(0, 75);
            formatInfoPanel.Name = "formatInfoPanel";
            formatInfoPanel.Size = new Size(783, 442);
            formatInfoPanel.TabIndex = 3;
            // 
            // pnlInfo
            // 
            pnlInfo.BackColor = Color.White;
            pnlInfo.Controls.Add(tlpProductionFormat);
            pnlInfo.Dock = DockStyle.Fill;
            pnlInfo.Location = new Point(0, 0);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Padding = new Padding(20);
            pnlInfo.Size = new Size(783, 442);
            pnlInfo.TabIndex = 6;
            // 
            // tlpProductionFormat
            // 
            tlpProductionFormat.BackColor = Color.Transparent;
            tlpProductionFormat.ColumnCount = 2;
            tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpProductionFormat.Controls.Add(pnlCancel, 1, 2);
            tlpProductionFormat.Controls.Add(chkIsActive, 1, 0);
            tlpProductionFormat.Controls.Add(pnlSave, 0, 2);
            tlpProductionFormat.Controls.Add(panel1, 1, 1);
            tlpProductionFormat.Controls.Add(pnlPath, 0, 1);
            tlpProductionFormat.Controls.Add(pnlName, 0, 0);
            tlpProductionFormat.Dock = DockStyle.Top;
            tlpProductionFormat.Location = new Point(20, 20);
            tlpProductionFormat.Name = "tlpProductionFormat";
            tlpProductionFormat.RowCount = 3;
            tlpProductionFormat.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpProductionFormat.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpProductionFormat.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpProductionFormat.Size = new Size(743, 283);
            tlpProductionFormat.TabIndex = 2;
            // 
            // pnlCancel
            // 
            pnlCancel.Dock = DockStyle.Fill;
            pnlCancel.Location = new Point(3, 203);
            pnlCancel.Name = "pnlCancel";
            pnlCancel.Padding = new Padding(15, 0, 0, 0);
            pnlCancel.Size = new Size(366, 77);
            pnlCancel.TabIndex = 7;
            // 
            // pnlSave
            // 
            pnlSave.Controls.Add(btnCancelFormat);
            pnlSave.Controls.Add(btnSaveFormat);
            pnlSave.Dock = DockStyle.Top;
            pnlSave.Location = new Point(375, 203);
            pnlSave.Name = "pnlSave";
            pnlSave.Padding = new Padding(0, 0, 15, 0);
            pnlSave.Size = new Size(365, 65);
            pnlSave.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(366, 94);
            panel1.TabIndex = 5;
            // 
            // pnlPath
            // 
            pnlPath.Controls.Add(cmbQuantityUnit);
            pnlPath.Controls.Add(lblQuantityUnit);
            pnlPath.Dock = DockStyle.Fill;
            pnlPath.Location = new Point(375, 103);
            pnlPath.Name = "pnlPath";
            pnlPath.Padding = new Padding(20, 0, 0, 0);
            pnlPath.Size = new Size(365, 94);
            pnlPath.TabIndex = 4;
            // 
            // pnlName
            // 
            pnlName.Controls.Add(txtFormatTitle);
            pnlName.Controls.Add(lblFormatTitle);
            pnlName.Dock = DockStyle.Fill;
            pnlName.Location = new Point(375, 3);
            pnlName.Name = "pnlName";
            pnlName.Padding = new Padding(20, 0, 0, 0);
            pnlName.Size = new Size(365, 94);
            pnlName.TabIndex = 0;
            // 
            // ProductionFormatEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(formatInfoPanel);
            Controls.Add(editHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ProductionFormatEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(783, 517);
            Resize += ProductionFormatEditPage_Resize;
            editHeaderPanel.ResumeLayout(false);
            editHeaderPanel.PerformLayout();
            formatInfoPanel.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            tlpProductionFormat.ResumeLayout(false);
            tlpProductionFormat.PerformLayout();
            pnlSave.ResumeLayout(false);
            pnlPath.ResumeLayout(false);
            pnlPath.PerformLayout();
            pnlName.ResumeLayout(false);
            pnlName.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel editHeaderPanel;
        private Label lblEditTitle;
        private Panel formatInfoP;
        private Label lblFormatTitle;
        private CheckBox chkIsActive;
        private ComboBox cmbQuantityUnit;
        private Label lblQuantityUnit;
        private TextBox txtFormatTitle;
        private Panel formatInfoPanel;
        private Button btnCancelFormat;
        private Button btnSaveFormat;
        private Panel pnlInfo;
        private TableLayoutPanel tlpProductionFormat;
        private Panel pnlCancel;
        private Panel pnlSave;
        private Panel panel1;
        private Panel pnlPath;
        private Panel pnlName;
    }
}
