namespace Chanel_Reports.Forms.Pages
{
    partial class ProducerEditPage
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
            producerInfoPanel = new Panel();
            producerPanelLayout = new Panel();
            tlpProducer = new TableLayoutPanel();
            pnlCancel = new Panel();
            pnlSave = new Panel();
            btnCancelProducer = new Button();
            btnSaveProducer = new Button();
            panel1 = new Panel();
            chkIsActive = new CheckBox();
            pnlPath = new Panel();
            txtFolderPath = new TextBox();
            lblFolderPath = new Label();
            pnlName = new Panel();
            txtFullName = new TextBox();
            lblFullName = new Label();
            editHeaderPanel.SuspendLayout();
            producerInfoPanel.SuspendLayout();
            producerPanelLayout.SuspendLayout();
            tlpProducer.SuspendLayout();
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
            editHeaderPanel.Size = new Size(746, 65);
            editHeaderPanel.TabIndex = 0;
            // 
            // lblEditTitle
            // 
            lblEditTitle.AutoSize = true;
            lblEditTitle.Location = new Point(603, 16);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(91, 18);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "افزودن تولیدکننده";
            // 
            // producerInfoPanel
            // 
            producerInfoPanel.BackColor = Color.Silver;
            producerInfoPanel.Controls.Add(producerPanelLayout);
            producerInfoPanel.Dock = DockStyle.Fill;
            producerInfoPanel.Location = new Point(0, 65);
            producerInfoPanel.Name = "producerInfoPanel";
            producerInfoPanel.Size = new Size(746, 455);
            producerInfoPanel.TabIndex = 1;
            // 
            // producerPanelLayout
            // 
            producerPanelLayout.BackColor = Color.White;
            producerPanelLayout.Controls.Add(tlpProducer);
            producerPanelLayout.Dock = DockStyle.Fill;
            producerPanelLayout.Location = new Point(0, 0);
            producerPanelLayout.Name = "producerPanelLayout";
            producerPanelLayout.Padding = new Padding(20);
            producerPanelLayout.Size = new Size(746, 455);
            producerPanelLayout.TabIndex = 5;
            // 
            // tlpProducer
            // 
            tlpProducer.BackColor = Color.Transparent;
            tlpProducer.ColumnCount = 2;
            tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpProducer.Controls.Add(pnlCancel, 1, 2);
            tlpProducer.Controls.Add(pnlSave, 0, 2);
            tlpProducer.Controls.Add(panel1, 1, 1);
            tlpProducer.Controls.Add(chkIsActive, 1, 0);
            tlpProducer.Controls.Add(pnlPath, 0, 1);
            tlpProducer.Controls.Add(pnlName, 0, 0);
            tlpProducer.Dock = DockStyle.Top;
            tlpProducer.Location = new Point(20, 20);
            tlpProducer.Name = "tlpProducer";
            tlpProducer.RowCount = 3;
            tlpProducer.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpProducer.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpProducer.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpProducer.Size = new Size(706, 283);
            tlpProducer.TabIndex = 1;
            // 
            // pnlCancel
            // 
            pnlCancel.Dock = DockStyle.Fill;
            pnlCancel.Location = new Point(3, 203);
            pnlCancel.Name = "pnlCancel";
            pnlCancel.Padding = new Padding(15, 0, 0, 0);
            pnlCancel.Size = new Size(347, 77);
            pnlCancel.TabIndex = 7;
            // 
            // pnlSave
            // 
            pnlSave.Controls.Add(btnCancelProducer);
            pnlSave.Controls.Add(btnSaveProducer);
            pnlSave.Dock = DockStyle.Top;
            pnlSave.Location = new Point(356, 203);
            pnlSave.Name = "pnlSave";
            pnlSave.Padding = new Padding(0, 0, 15, 0);
            pnlSave.Size = new Size(347, 65);
            pnlSave.TabIndex = 6;
            // 
            // btnCancelProducer
            // 
            btnCancelProducer.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelProducer.Cursor = Cursors.Hand;
            btnCancelProducer.FlatAppearance.BorderSize = 0;
            btnCancelProducer.FlatStyle = FlatStyle.Flat;
            btnCancelProducer.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelProducer.Location = new Point(0, 12);
            btnCancelProducer.Name = "btnCancelProducer";
            btnCancelProducer.Size = new Size(115, 40);
            btnCancelProducer.TabIndex = 3;
            btnCancelProducer.Text = "انصراف";
            btnCancelProducer.UseVisualStyleBackColor = false;
            // 
            // btnSaveProducer
            // 
            btnSaveProducer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveProducer.BackColor = Color.Gray;
            btnSaveProducer.Cursor = Cursors.Hand;
            btnSaveProducer.FlatAppearance.BorderSize = 0;
            btnSaveProducer.FlatStyle = FlatStyle.Flat;
            btnSaveProducer.ForeColor = Color.White;
            btnSaveProducer.Location = new Point(189, 12);
            btnSaveProducer.Name = "btnSaveProducer";
            btnSaveProducer.Size = new Size(140, 40);
            btnSaveProducer.TabIndex = 2;
            btnSaveProducer.Text = "ذخیره اطلاعات";
            btnSaveProducer.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(347, 94);
            panel1.TabIndex = 5;
            // 
            // chkIsActive
            // 
            chkIsActive.Anchor = AnchorStyles.Left;
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(302, 39);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(48, 22);
            chkIsActive.TabIndex = 2;
            chkIsActive.Text = "فعال";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // pnlPath
            // 
            pnlPath.Controls.Add(txtFolderPath);
            pnlPath.Controls.Add(lblFolderPath);
            pnlPath.Dock = DockStyle.Fill;
            pnlPath.Location = new Point(356, 103);
            pnlPath.Name = "pnlPath";
            pnlPath.Padding = new Padding(20, 0, 0, 0);
            pnlPath.Size = new Size(347, 94);
            pnlPath.TabIndex = 4;
            // 
            // txtFolderPath
            // 
            txtFolderPath.Dock = DockStyle.Top;
            txtFolderPath.Location = new Point(20, 18);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.ReadOnly = true;
            txtFolderPath.RightToLeft = RightToLeft.No;
            txtFolderPath.Size = new Size(327, 26);
            txtFolderPath.TabIndex = 4;
            // 
            // lblFolderPath
            // 
            lblFolderPath.AutoSize = true;
            lblFolderPath.Dock = DockStyle.Top;
            lblFolderPath.Location = new Point(20, 0);
            lblFolderPath.Name = "lblFolderPath";
            lblFolderPath.Size = new Size(58, 18);
            lblFolderPath.TabIndex = 3;
            lblFolderPath.Text = "مسیر پوشه";
            // 
            // pnlName
            // 
            pnlName.Controls.Add(txtFullName);
            pnlName.Controls.Add(lblFullName);
            pnlName.Dock = DockStyle.Fill;
            pnlName.Location = new Point(356, 3);
            pnlName.Name = "pnlName";
            pnlName.Padding = new Padding(20, 0, 0, 0);
            pnlName.Size = new Size(347, 94);
            pnlName.TabIndex = 0;
            // 
            // txtFullName
            // 
            txtFullName.Dock = DockStyle.Top;
            txtFullName.Location = new Point(20, 18);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(327, 26);
            txtFullName.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Dock = DockStyle.Top;
            lblFullName.Location = new Point(20, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(87, 18);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "نام و نام خانوادگی";
            // 
            // ProducerEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(producerInfoPanel);
            Controls.Add(editHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ProducerEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(746, 520);
            Resize += ProducerEditPage_Resize;
            editHeaderPanel.ResumeLayout(false);
            editHeaderPanel.PerformLayout();
            producerInfoPanel.ResumeLayout(false);
            producerPanelLayout.ResumeLayout(false);
            tlpProducer.ResumeLayout(false);
            tlpProducer.PerformLayout();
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
        private Panel producerInfoPanel;
        private Label lblFullName;
        private TextBox txtFullName;
        private Button btnCancelProducer;
        private Button btnSaveProducer;
        private CheckBox chkIsActive;
        private TextBox txtFolderPath;
        private Label lblFolderPath;
        private Panel producerPanelLayout;
        private TableLayoutPanel tlpProducer;
        private Panel pnlCancel;
        private Panel pnlSave;
        private Panel panel1;
        private Panel pnlPath;
        private Panel pnlName;
    }
}
