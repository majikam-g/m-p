namespace Chanel_Reports.Forms.Pages
{
    partial class ContentProducerEditPage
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
            infoPanel = new Panel();
            tlpContentProducer = new TableLayoutPanel();
            pnlCancel = new Panel();
            pnlSave = new Panel();
            btnCancelProducer = new Button();
            btnSaveContentProducer = new Button();
            panel1 = new Panel();
            pnlPath = new Panel();
            txtFolderPath = new TextBox();
            lblFolderPath = new Label();
            pnlName = new Panel();
            txtFullName = new TextBox();
            lblFullName = new Label();
            chkIsActive = new CheckBox();
            editHeaderPanel.SuspendLayout();
            producerInfoPanel.SuspendLayout();
            infoPanel.SuspendLayout();
            tlpContentProducer.SuspendLayout();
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
            lblEditTitle.Size = new Size(113, 18);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "افزودن تهیه‌کننده محتوا";
            // 
            // producerInfoPanel
            // 
            producerInfoPanel.BackColor = Color.Silver;
            producerInfoPanel.Controls.Add(infoPanel);
            producerInfoPanel.Dock = DockStyle.Fill;
            producerInfoPanel.Location = new Point(0, 65);
            producerInfoPanel.Name = "producerInfoPanel";
            producerInfoPanel.Size = new Size(746, 455);
            producerInfoPanel.TabIndex = 1;
            // 
            // infoPanel
            // 
            infoPanel.BackColor = Color.White;
            infoPanel.Controls.Add(tlpContentProducer);
            infoPanel.Dock = DockStyle.Fill;
            infoPanel.Location = new Point(0, 0);
            infoPanel.Name = "infoPanel";
            infoPanel.Padding = new Padding(20);
            infoPanel.Size = new Size(746, 455);
            infoPanel.TabIndex = 2;
            // 
            // tlpContentProducer
            // 
            tlpContentProducer.BackColor = Color.Transparent;
            tlpContentProducer.ColumnCount = 2;
            tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpContentProducer.Controls.Add(pnlCancel, 1, 2);
            tlpContentProducer.Controls.Add(pnlSave, 0, 2);
            tlpContentProducer.Controls.Add(panel1, 1, 1);
            tlpContentProducer.Controls.Add(pnlPath, 0, 1);
            tlpContentProducer.Controls.Add(pnlName, 0, 0);
            tlpContentProducer.Controls.Add(chkIsActive, 1, 0);
            tlpContentProducer.Dock = DockStyle.Top;
            tlpContentProducer.Location = new Point(20, 20);
            tlpContentProducer.Name = "tlpContentProducer";
            tlpContentProducer.RowCount = 3;
            tlpContentProducer.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpContentProducer.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpContentProducer.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpContentProducer.Size = new Size(706, 283);
            tlpContentProducer.TabIndex = 0;
            tlpContentProducer.Resize += tlpContentProducer_Resize;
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
            pnlSave.Controls.Add(btnSaveContentProducer);
            pnlSave.Dock = DockStyle.Top;
            pnlSave.Location = new Point(356, 203);
            pnlSave.Name = "pnlSave";
            pnlSave.Padding = new Padding(0, 0, 15, 0);
            pnlSave.Size = new Size(347, 65);
            pnlSave.TabIndex = 6;
            // 
            // btnCancelProducer
            // 
            btnCancelProducer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelProducer.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelProducer.Cursor = Cursors.Hand;
            btnCancelProducer.FlatAppearance.BorderSize = 0;
            btnCancelProducer.FlatStyle = FlatStyle.Flat;
            btnCancelProducer.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelProducer.Location = new Point(3, 13);
            btnCancelProducer.Name = "btnCancelProducer";
            btnCancelProducer.Size = new Size(110, 40);
            btnCancelProducer.TabIndex = 3;
            btnCancelProducer.Text = "انصراف";
            btnCancelProducer.UseVisualStyleBackColor = false;
            // 
            // btnSaveContentProducer
            // 
            btnSaveContentProducer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveContentProducer.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveContentProducer.Cursor = Cursors.Hand;
            btnSaveContentProducer.FlatAppearance.BorderSize = 0;
            btnSaveContentProducer.FlatStyle = FlatStyle.Flat;
            btnSaveContentProducer.ForeColor = Color.White;
            btnSaveContentProducer.Location = new Point(189, 13);
            btnSaveContentProducer.Name = "btnSaveContentProducer";
            btnSaveContentProducer.Size = new Size(140, 40);
            btnSaveContentProducer.TabIndex = 2;
            btnSaveContentProducer.Text = "ذخیره اطلاعات";
            btnSaveContentProducer.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(347, 94);
            panel1.TabIndex = 5;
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
            txtFolderPath.TabIndex = 6;
            // 
            // lblFolderPath
            // 
            lblFolderPath.AutoSize = true;
            lblFolderPath.Dock = DockStyle.Top;
            lblFolderPath.Location = new Point(20, 0);
            lblFolderPath.Name = "lblFolderPath";
            lblFolderPath.Size = new Size(58, 18);
            lblFolderPath.TabIndex = 5;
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
            txtFullName.Location = new Point(20, 35);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(327, 26);
            txtFullName.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Dock = DockStyle.Top;
            lblFullName.Location = new Point(20, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(327, 35);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "نام و نام خانوادگی";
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
            chkIsActive.TabIndex = 3;
            chkIsActive.Text = "فعال";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // ContentProducerEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(producerInfoPanel);
            Controls.Add(editHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ContentProducerEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(746, 520);
            editHeaderPanel.ResumeLayout(false);
            editHeaderPanel.PerformLayout();
            producerInfoPanel.ResumeLayout(false);
            infoPanel.ResumeLayout(false);
            tlpContentProducer.ResumeLayout(false);
            tlpContentProducer.PerformLayout();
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
        private Button btnSaveContentProducer;
        private CheckBox chkIsActive;
        private TextBox txtFolderPath;
        private Label lblFolderPath;
        private Panel infoPanel;
        private TableLayoutPanel tlpContentProducer;
        private Panel pnlPath;
        private Panel pnlName;
        private Panel panel1;
        private Panel pnlCancel;
        private Panel pnlSave;
    }
}
