namespace Chanel_Reports.Forms.Pages
{
    partial class TopicsPage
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
            topicsHeaderPanel = new Panel();
            lblTopicsDescription = new Label();
            lblTopicsTitle = new Label();
            tblContentTopics = new TableLayoutPanel();
            panel5 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnAddSubTopic = new Button();
            panel2 = new Panel();
            txtSubTopicSearch = new TextBox();
            dgvMainTopics = new DataGridView();
            panel1 = new Panel();
            txtMainTopicSearch = new TextBox();
            panel3 = new Panel();
            dgvSubTopics = new DataGridView();
            panel4 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnAddMainTopic = new Button();
            topicsHeaderPanel.SuspendLayout();
            tblContentTopics.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMainTopics).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubTopics).BeginInit();
            panel4.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // topicsHeaderPanel
            // 
            topicsHeaderPanel.Controls.Add(lblTopicsDescription);
            topicsHeaderPanel.Controls.Add(lblTopicsTitle);
            topicsHeaderPanel.Dock = DockStyle.Top;
            topicsHeaderPanel.Location = new Point(0, 0);
            topicsHeaderPanel.Name = "topicsHeaderPanel";
            topicsHeaderPanel.Size = new Size(602, 75);
            topicsHeaderPanel.TabIndex = 0;
            // 
            // lblTopicsDescription
            // 
            lblTopicsDescription.Anchor = AnchorStyles.None;
            lblTopicsDescription.AutoSize = true;
            lblTopicsDescription.Location = new Point(354, 54);
            lblTopicsDescription.Name = "lblTopicsDescription";
            lblTopicsDescription.Size = new Size(248, 18);
            lblTopicsDescription.TabIndex = 1;
            lblTopicsDescription.Text = "مدیریت موضوعات اصلی و زیرموضوع‌های مرتبط با آن‌ها";
            lblTopicsDescription.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTopicsTitle
            // 
            lblTopicsTitle.Anchor = AnchorStyles.None;
            lblTopicsTitle.AutoSize = true;
            lblTopicsTitle.Location = new Point(515, 15);
            lblTopicsTitle.Name = "lblTopicsTitle";
            lblTopicsTitle.Size = new Size(87, 18);
            lblTopicsTitle.TabIndex = 0;
            lblTopicsTitle.Text = "مدیریت موضوعات";
            // 
            // tblContentTopics
            // 
            tblContentTopics.ColumnCount = 4;
            tblContentTopics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblContentTopics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblContentTopics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblContentTopics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblContentTopics.Controls.Add(panel5, 2, 0);
            tblContentTopics.Controls.Add(panel2, 3, 0);
            tblContentTopics.Controls.Add(dgvMainTopics, 0, 1);
            tblContentTopics.Controls.Add(panel1, 1, 0);
            tblContentTopics.Controls.Add(panel3, 2, 1);
            tblContentTopics.Controls.Add(panel4, 0, 0);
            tblContentTopics.Dock = DockStyle.Fill;
            tblContentTopics.Location = new Point(0, 75);
            tblContentTopics.Name = "tblContentTopics";
            tblContentTopics.RowCount = 2;
            tblContentTopics.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tblContentTopics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblContentTopics.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblContentTopics.Size = new Size(602, 322);
            tblContentTopics.TabIndex = 2;
            // 
            // panel5
            // 
            panel5.Controls.Add(tableLayoutPanel2);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(155, 3);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(0, 0, 30, 0);
            panel5.Size = new Size(144, 59);
            panel5.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(btnAddSubTopic, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(114, 59);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btnAddSubTopic
            // 
            btnAddSubTopic.Anchor = AnchorStyles.None;
            btnAddSubTopic.Location = new Point(3, 16);
            btnAddSubTopic.Name = "btnAddSubTopic";
            btnAddSubTopic.Size = new Size(108, 26);
            btnAddSubTopic.TabIndex = 2;
            btnAddSubTopic.Text = "افزودن موضوع فرعی";
            btnAddSubTopic.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtSubTopicSearch);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5, 0, 0, 0);
            panel2.Size = new Size(146, 59);
            panel2.TabIndex = 4;
            // 
            // txtSubTopicSearch
            // 
            txtSubTopicSearch.Anchor = AnchorStyles.None;
            txtSubTopicSearch.Location = new Point(5, 30);
            txtSubTopicSearch.Name = "txtSubTopicSearch";
            txtSubTopicSearch.Size = new Size(100, 26);
            txtSubTopicSearch.TabIndex = 3;
            // 
            // dgvMainTopics
            // 
            dgvMainTopics.AllowUserToAddRows = false;
            dgvMainTopics.AllowUserToDeleteRows = false;
            dgvMainTopics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tblContentTopics.SetColumnSpan(dgvMainTopics, 2);
            dgvMainTopics.Location = new Point(354, 68);
            dgvMainTopics.Name = "dgvMainTopics";
            dgvMainTopics.ReadOnly = true;
            dgvMainTopics.Size = new Size(245, 146);
            dgvMainTopics.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtMainTopicSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(305, 3);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5, 0, 0, 0);
            panel1.Size = new Size(144, 59);
            panel1.TabIndex = 3;
            // 
            // txtMainTopicSearch
            // 
            txtMainTopicSearch.Anchor = AnchorStyles.None;
            txtMainTopicSearch.Location = new Point(5, 30);
            txtMainTopicSearch.Name = "txtMainTopicSearch";
            txtMainTopicSearch.Size = new Size(100, 26);
            txtMainTopicSearch.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(243, 246, 250);
            tblContentTopics.SetColumnSpan(panel3, 2);
            panel3.Controls.Add(dgvSubTopics);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 68);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(0, 0, 10, 0);
            panel3.Size = new Size(296, 251);
            panel3.TabIndex = 2;
            // 
            // dgvSubTopics
            // 
            dgvSubTopics.AllowUserToAddRows = false;
            dgvSubTopics.AllowUserToDeleteRows = false;
            dgvSubTopics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubTopics.Location = new Point(23, 3);
            dgvSubTopics.Name = "dgvSubTopics";
            dgvSubTopics.ReadOnly = true;
            dgvSubTopics.Size = new Size(102, 119);
            dgvSubTopics.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.Controls.Add(tableLayoutPanel1);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(455, 3);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(0, 0, 20, 0);
            panel4.Size = new Size(144, 59);
            panel4.TabIndex = 5;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(btnAddMainTopic, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(124, 59);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btnAddMainTopic
            // 
            btnAddMainTopic.Anchor = AnchorStyles.None;
            btnAddMainTopic.Location = new Point(3, 9);
            btnAddMainTopic.Name = "btnAddMainTopic";
            btnAddMainTopic.Size = new Size(118, 40);
            btnAddMainTopic.TabIndex = 1;
            btnAddMainTopic.Text = "افزودن موضوع اصلی";
            btnAddMainTopic.UseVisualStyleBackColor = true;
            // 
            // TopicsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(tblContentTopics);
            Controls.Add(topicsHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "TopicsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(602, 397);
            topicsHeaderPanel.ResumeLayout(false);
            topicsHeaderPanel.PerformLayout();
            tblContentTopics.ResumeLayout(false);
            panel5.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMainTopics).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSubTopics).EndInit();
            panel4.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel topicsHeaderPanel;
        private Label lblTopicsTitle;
        private Label lblTopicsDescription;
        private TableLayoutPanel tblContentTopics;
        private TextBox txtMainTopicSearch;
        private Button btnAddMainTopic;
        private DataGridView dgvSubTopics;
        private TextBox txtSubTopicSearch;
        private Button btnAddSubTopic;
        private DataGridView dgvMainTopics;
        private Panel panel2;
        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel5;
        private TableLayoutPanel tableLayoutPanel2;
    }
}
