namespace Chanel_Reports.Forms.Pages
{
    partial class TopicEditPage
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
            topicInfoPanel = new Panel();
            topicPanelLayout = new Panel();
            tlpTopic = new TableLayoutPanel();
            pnlCancel = new Panel();
            pnlSave = new Panel();
            btnCancelTopic = new Button();
            btnSaveTopic = new Button();
            chkIsActive = new CheckBox();
            panel1 = new Panel();
            pnlPath = new Panel();
            cmbMainTopic = new ComboBox();
            lblMainTopic = new Label();
            pnlName = new Panel();
            txtTopicTitle = new TextBox();
            lblTopicTitle = new Label();
            editHeaderPanel.SuspendLayout();
            topicInfoPanel.SuspendLayout();
            topicPanelLayout.SuspendLayout();
            tlpTopic.SuspendLayout();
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
            editHeaderPanel.Size = new Size(774, 65);
            editHeaderPanel.TabIndex = 0;
            // 
            // lblEditTitle
            // 
            lblEditTitle.AutoSize = true;
            lblEditTitle.Location = new Point(484, 19);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(42, 18);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "label1";
            // 
            // topicInfoPanel
            // 
            topicInfoPanel.BackColor = Color.Gainsboro;
            topicInfoPanel.Controls.Add(topicPanelLayout);
            topicInfoPanel.Dock = DockStyle.Fill;
            topicInfoPanel.Location = new Point(0, 65);
            topicInfoPanel.Name = "topicInfoPanel";
            topicInfoPanel.Size = new Size(774, 482);
            topicInfoPanel.TabIndex = 1;
            // 
            // topicPanelLayout
            // 
            topicPanelLayout.BackColor = Color.White;
            topicPanelLayout.Controls.Add(tlpTopic);
            topicPanelLayout.Dock = DockStyle.Fill;
            topicPanelLayout.Location = new Point(0, 0);
            topicPanelLayout.Name = "topicPanelLayout";
            topicPanelLayout.Padding = new Padding(20);
            topicPanelLayout.Size = new Size(774, 482);
            topicPanelLayout.TabIndex = 6;
            // 
            // tlpTopic
            // 
            tlpTopic.BackColor = Color.Transparent;
            tlpTopic.ColumnCount = 2;
            tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTopic.Controls.Add(pnlCancel, 1, 2);
            tlpTopic.Controls.Add(pnlSave, 0, 2);
            tlpTopic.Controls.Add(chkIsActive, 1, 0);
            tlpTopic.Controls.Add(panel1, 1, 1);
            tlpTopic.Controls.Add(pnlPath, 0, 1);
            tlpTopic.Controls.Add(pnlName, 0, 0);
            tlpTopic.Dock = DockStyle.Top;
            tlpTopic.Location = new Point(20, 20);
            tlpTopic.Name = "tlpTopic";
            tlpTopic.RowCount = 3;
            tlpTopic.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpTopic.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpTopic.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpTopic.Size = new Size(734, 283);
            tlpTopic.TabIndex = 1;
            // 
            // pnlCancel
            // 
            pnlCancel.Dock = DockStyle.Fill;
            pnlCancel.Location = new Point(3, 203);
            pnlCancel.Name = "pnlCancel";
            pnlCancel.Padding = new Padding(15, 0, 0, 0);
            pnlCancel.Size = new Size(361, 77);
            pnlCancel.TabIndex = 7;
            // 
            // pnlSave
            // 
            pnlSave.Controls.Add(btnCancelTopic);
            pnlSave.Controls.Add(btnSaveTopic);
            pnlSave.Dock = DockStyle.Top;
            pnlSave.Location = new Point(370, 203);
            pnlSave.Name = "pnlSave";
            pnlSave.Padding = new Padding(0, 0, 15, 0);
            pnlSave.Size = new Size(361, 65);
            pnlSave.TabIndex = 6;
            // 
            // btnCancelTopic
            // 
            btnCancelTopic.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelTopic.Cursor = Cursors.Hand;
            btnCancelTopic.FlatAppearance.BorderSize = 0;
            btnCancelTopic.FlatStyle = FlatStyle.Flat;
            btnCancelTopic.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelTopic.Location = new Point(0, 12);
            btnCancelTopic.Name = "btnCancelTopic";
            btnCancelTopic.Size = new Size(115, 40);
            btnCancelTopic.TabIndex = 4;
            btnCancelTopic.Text = "انصراف";
            btnCancelTopic.UseVisualStyleBackColor = false;
            // 
            // btnSaveTopic
            // 
            btnSaveTopic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveTopic.Location = new Point(203, 12);
            btnSaveTopic.Name = "btnSaveTopic";
            btnSaveTopic.Size = new Size(140, 40);
            btnSaveTopic.TabIndex = 0;
            btnSaveTopic.Text = "ذخیره";
            btnSaveTopic.UseVisualStyleBackColor = true;
            // 
            // chkIsActive
            // 
            chkIsActive.Anchor = AnchorStyles.Left;
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(316, 39);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(48, 22);
            chkIsActive.TabIndex = 3;
            chkIsActive.Text = "فعال";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(361, 94);
            panel1.TabIndex = 5;
            // 
            // pnlPath
            // 
            pnlPath.Controls.Add(cmbMainTopic);
            pnlPath.Controls.Add(lblMainTopic);
            pnlPath.Dock = DockStyle.Fill;
            pnlPath.Location = new Point(370, 103);
            pnlPath.Name = "pnlPath";
            pnlPath.Padding = new Padding(20, 0, 0, 0);
            pnlPath.Size = new Size(361, 94);
            pnlPath.TabIndex = 4;
            // 
            // cmbMainTopic
            // 
            cmbMainTopic.Dock = DockStyle.Top;
            cmbMainTopic.FormattingEnabled = true;
            cmbMainTopic.Location = new Point(20, 18);
            cmbMainTopic.Name = "cmbMainTopic";
            cmbMainTopic.Size = new Size(341, 26);
            cmbMainTopic.TabIndex = 2;
            // 
            // lblMainTopic
            // 
            lblMainTopic.AutoSize = true;
            lblMainTopic.Dock = DockStyle.Top;
            lblMainTopic.Location = new Point(20, 0);
            lblMainTopic.Name = "lblMainTopic";
            lblMainTopic.Size = new Size(65, 18);
            lblMainTopic.TabIndex = 0;
            lblMainTopic.Text = "موضوع اصلی";
            // 
            // pnlName
            // 
            pnlName.Controls.Add(txtTopicTitle);
            pnlName.Controls.Add(lblTopicTitle);
            pnlName.Dock = DockStyle.Fill;
            pnlName.Location = new Point(370, 3);
            pnlName.Name = "pnlName";
            pnlName.Padding = new Padding(20, 0, 0, 0);
            pnlName.Size = new Size(361, 94);
            pnlName.TabIndex = 0;
            // 
            // txtTopicTitle
            // 
            txtTopicTitle.Dock = DockStyle.Top;
            txtTopicTitle.Location = new Point(20, 18);
            txtTopicTitle.Name = "txtTopicTitle";
            txtTopicTitle.Size = new Size(341, 26);
            txtTopicTitle.TabIndex = 1;
            // 
            // lblTopicTitle
            // 
            lblTopicTitle.AutoSize = true;
            lblTopicTitle.Dock = DockStyle.Top;
            lblTopicTitle.Location = new Point(20, 0);
            lblTopicTitle.Name = "lblTopicTitle";
            lblTopicTitle.Size = new Size(66, 18);
            lblTopicTitle.TabIndex = 0;
            lblTopicTitle.Text = "عنوان موضوع";
            // 
            // TopicEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(topicInfoPanel);
            Controls.Add(editHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "TopicEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(774, 547);
            Resize += TopicEditPage_Resize;
            editHeaderPanel.ResumeLayout(false);
            editHeaderPanel.PerformLayout();
            topicInfoPanel.ResumeLayout(false);
            topicPanelLayout.ResumeLayout(false);
            tlpTopic.ResumeLayout(false);
            tlpTopic.PerformLayout();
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
        private Panel topicInfoPanel;
        private Label lblTopicTitle;
        private TextBox txtTopicTitle;
        private Label lblMainTopic;
        private ComboBox cmbMainTopic;
        private Button btnSaveTopic;
        private CheckBox chkIsActive;
        private Panel topicPanelLayout;
        private TableLayoutPanel tlpTopic;
        private Panel pnlCancel;
        private Panel pnlSave;
        private Panel panel1;
        private Panel pnlPath;
        private Panel pnlName;
        private Button btnCancelTopic;
    }
}
