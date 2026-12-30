namespace Chanel_Reports.Forms.Pages
{
    partial class DashboardPage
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
            activityPanel = new Panel();
            tbllogLayoutPanel = new TableLayoutPanel();
            lblActivityDescription = new Label();
            lblActivityTitle = new Label();
            pnlTitle = new Panel();
            lblPageDescription = new Label();
            lblPageTitle = new Label();
            cardContents = new Panel();
            lblContentsCount = new Label();
            lblContentsTitle = new Label();
            cardProductions = new Panel();
            lblProductionsCount = new Label();
            lblProductionsTitle = new Label();
            cardPublications = new Panel();
            lblPublicationsCount = new Label();
            lblPublicationsTitle = new Label();
            cardUnpublishedProductionsCount = new Panel();
            lblUnpublishedProductionsCount = new Label();
            lblUnpublishedProductions = new Label();
            cardInProgress = new Panel();
            lblInProgressCount = new Label();
            lblInProgressTitle = new Label();
            pnlDashbordContent = new Panel();
            tblDashbordPanel = new TableLayoutPanel();
            pnlUnproducedcontent = new Panel();
            lblUnproducedcontentCount = new Label();
            lblUnproducedcontent = new Label();
            activityPanel.SuspendLayout();
            tbllogLayoutPanel.SuspendLayout();
            pnlTitle.SuspendLayout();
            cardContents.SuspendLayout();
            cardProductions.SuspendLayout();
            cardPublications.SuspendLayout();
            cardUnpublishedProductionsCount.SuspendLayout();
            cardInProgress.SuspendLayout();
            pnlDashbordContent.SuspendLayout();
            tblDashbordPanel.SuspendLayout();
            pnlUnproducedcontent.SuspendLayout();
            SuspendLayout();
            // 
            // activityPanel
            // 
            activityPanel.BackColor = Color.White;
            activityPanel.BorderStyle = BorderStyle.FixedSingle;
            tblDashbordPanel.SetColumnSpan(activityPanel, 2);
            activityPanel.Controls.Add(tbllogLayoutPanel);
            activityPanel.Dock = DockStyle.Fill;
            activityPanel.Location = new Point(11, 11);
            activityPanel.Margin = new Padding(7);
            activityPanel.Name = "activityPanel";
            activityPanel.Padding = new Padding(15);
            tblDashbordPanel.SetRowSpan(activityPanel, 3);
            activityPanel.Size = new Size(321, 478);
            activityPanel.TabIndex = 1;
            // 
            // tbllogLayoutPanel
            // 
            tbllogLayoutPanel.ColumnCount = 1;
            tbllogLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbllogLayoutPanel.Controls.Add(lblActivityDescription, 0, 1);
            tbllogLayoutPanel.Controls.Add(lblActivityTitle, 0, 0);
            tbllogLayoutPanel.Dock = DockStyle.Fill;
            tbllogLayoutPanel.Location = new Point(15, 15);
            tbllogLayoutPanel.Name = "tbllogLayoutPanel";
            tbllogLayoutPanel.RowCount = 2;
            tbllogLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tbllogLayoutPanel.RowStyles.Add(new RowStyle());
            tbllogLayoutPanel.Size = new Size(289, 446);
            tbllogLayoutPanel.TabIndex = 2;
            // 
            // lblActivityDescription
            // 
            lblActivityDescription.Dock = DockStyle.Fill;
            lblActivityDescription.ForeColor = Color.FromArgb(140, 150, 165);
            lblActivityDescription.Location = new Point(3, 58);
            lblActivityDescription.Name = "lblActivityDescription";
            lblActivityDescription.Size = new Size(283, 388);
            lblActivityDescription.TabIndex = 1;
            lblActivityDescription.Text = "هنوز فعالیتی برای نمایش ثبت نشده است.";
            lblActivityDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblActivityTitle
            // 
            lblActivityTitle.Dock = DockStyle.Top;
            lblActivityTitle.Font = new Font("B Yekan", 11F);
            lblActivityTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblActivityTitle.Location = new Point(3, 0);
            lblActivityTitle.Name = "lblActivityTitle";
            lblActivityTitle.Size = new Size(283, 50);
            lblActivityTitle.TabIndex = 0;
            lblActivityTitle.Text = "فعالیت‌های اخیر";
            lblActivityTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.White;
            pnlTitle.Controls.Add(lblPageDescription);
            pnlTitle.Controls.Add(lblPageTitle);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(677, 80);
            pnlTitle.TabIndex = 0;
            // 
            // lblPageDescription
            // 
            lblPageDescription.Anchor = AnchorStyles.Right;
            lblPageDescription.AutoSize = true;
            lblPageDescription.ForeColor = Color.FromArgb(120, 132, 150);
            lblPageDescription.Location = new Point(479, 50);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(198, 18);
            lblPageDescription.TabIndex = 0;
            lblPageDescription.Text = "نمای کلی وضعیت محتوا، تولیدات و انتشارها";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPageTitle
            // 
            lblPageTitle.Anchor = AnchorStyles.Right;
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("B Yekan", 13F);
            lblPageTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblPageTitle.Location = new Point(607, 12);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(70, 27);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "داشبورد";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardContents
            // 
            cardContents.BackColor = Color.White;
            cardContents.BorderStyle = BorderStyle.FixedSingle;
            cardContents.Controls.Add(lblContentsCount);
            cardContents.Controls.Add(lblContentsTitle);
            cardContents.Dock = DockStyle.Fill;
            cardContents.Location = new Point(513, 11);
            cardContents.Margin = new Padding(7);
            cardContents.Name = "cardContents";
            cardContents.Size = new Size(153, 150);
            cardContents.TabIndex = 5;
            // 
            // lblContentsCount
            // 
            lblContentsCount.Anchor = AnchorStyles.None;
            lblContentsCount.Font = new Font("B Yekan", 11F);
            lblContentsCount.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentsCount.Location = new Point(-11, 79);
            lblContentsCount.Name = "lblContentsCount";
            lblContentsCount.Size = new Size(173, 50);
            lblContentsCount.TabIndex = 1;
            lblContentsCount.Text = "0";
            lblContentsCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblContentsTitle
            // 
            lblContentsTitle.Anchor = AnchorStyles.None;
            lblContentsTitle.Font = new Font("B Yekan", 10F);
            lblContentsTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentsTitle.Location = new Point(-11, 20);
            lblContentsTitle.Name = "lblContentsTitle";
            lblContentsTitle.Size = new Size(173, 50);
            lblContentsTitle.TabIndex = 0;
            lblContentsTitle.Text = "تعداد محتواها";
            lblContentsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardProductions
            // 
            cardProductions.BackColor = Color.White;
            cardProductions.BorderStyle = BorderStyle.FixedSingle;
            cardProductions.Controls.Add(lblProductionsCount);
            cardProductions.Controls.Add(lblProductionsTitle);
            cardProductions.Dock = DockStyle.Fill;
            cardProductions.Location = new Point(513, 175);
            cardProductions.Margin = new Padding(7);
            cardProductions.Name = "cardProductions";
            cardProductions.Size = new Size(153, 150);
            cardProductions.TabIndex = 6;
            // 
            // lblProductionsCount
            // 
            lblProductionsCount.Anchor = AnchorStyles.None;
            lblProductionsCount.Font = new Font("B Yekan", 11F);
            lblProductionsCount.ForeColor = Color.FromArgb(40, 52, 70);
            lblProductionsCount.Location = new Point(-11, 80);
            lblProductionsCount.Name = "lblProductionsCount";
            lblProductionsCount.Size = new Size(173, 50);
            lblProductionsCount.TabIndex = 2;
            lblProductionsCount.Text = "0";
            lblProductionsCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProductionsTitle
            // 
            lblProductionsTitle.Anchor = AnchorStyles.None;
            lblProductionsTitle.Font = new Font("B Yekan", 10F);
            lblProductionsTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblProductionsTitle.Location = new Point(-11, 20);
            lblProductionsTitle.Name = "lblProductionsTitle";
            lblProductionsTitle.Size = new Size(173, 50);
            lblProductionsTitle.TabIndex = 1;
            lblProductionsTitle.Text = "تعداد تولیدات";
            lblProductionsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardPublications
            // 
            cardPublications.BackColor = Color.White;
            cardPublications.BorderStyle = BorderStyle.FixedSingle;
            cardPublications.Controls.Add(lblPublicationsCount);
            cardPublications.Controls.Add(lblPublicationsTitle);
            cardPublications.Dock = DockStyle.Fill;
            cardPublications.Location = new Point(513, 339);
            cardPublications.Margin = new Padding(7);
            cardPublications.Name = "cardPublications";
            cardPublications.Size = new Size(153, 150);
            cardPublications.TabIndex = 7;
            // 
            // lblPublicationsCount
            // 
            lblPublicationsCount.Anchor = AnchorStyles.None;
            lblPublicationsCount.Font = new Font("B Yekan", 11F);
            lblPublicationsCount.ForeColor = Color.FromArgb(40, 52, 70);
            lblPublicationsCount.Location = new Point(-11, 85);
            lblPublicationsCount.Name = "lblPublicationsCount";
            lblPublicationsCount.Size = new Size(173, 45);
            lblPublicationsCount.TabIndex = 2;
            lblPublicationsCount.Text = "0";
            lblPublicationsCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPublicationsTitle
            // 
            lblPublicationsTitle.Anchor = AnchorStyles.None;
            lblPublicationsTitle.Font = new Font("B Yekan", 10F);
            lblPublicationsTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblPublicationsTitle.Location = new Point(-13, 19);
            lblPublicationsTitle.Name = "lblPublicationsTitle";
            lblPublicationsTitle.Size = new Size(173, 50);
            lblPublicationsTitle.TabIndex = 0;
            lblPublicationsTitle.Text = "تعداد انتشارها";
            lblPublicationsTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardUnpublishedProductionsCount
            // 
            cardUnpublishedProductionsCount.BackColor = Color.White;
            cardUnpublishedProductionsCount.BorderStyle = BorderStyle.FixedSingle;
            cardUnpublishedProductionsCount.Controls.Add(lblUnpublishedProductionsCount);
            cardUnpublishedProductionsCount.Controls.Add(lblUnpublishedProductions);
            cardUnpublishedProductionsCount.Dock = DockStyle.Fill;
            cardUnpublishedProductionsCount.Location = new Point(346, 339);
            cardUnpublishedProductionsCount.Margin = new Padding(7);
            cardUnpublishedProductionsCount.Name = "cardUnpublishedProductionsCount";
            cardUnpublishedProductionsCount.Size = new Size(153, 150);
            cardUnpublishedProductionsCount.TabIndex = 8;
            // 
            // lblUnpublishedProductionsCount
            // 
            lblUnpublishedProductionsCount.Anchor = AnchorStyles.None;
            lblUnpublishedProductionsCount.Font = new Font("B Yekan", 11F);
            lblUnpublishedProductionsCount.ForeColor = Color.FromArgb(40, 52, 70);
            lblUnpublishedProductionsCount.Location = new Point(-11, 82);
            lblUnpublishedProductionsCount.Name = "lblUnpublishedProductionsCount";
            lblUnpublishedProductionsCount.Size = new Size(173, 50);
            lblUnpublishedProductionsCount.TabIndex = 2;
            lblUnpublishedProductionsCount.Text = "0";
            lblUnpublishedProductionsCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUnpublishedProductions
            // 
            lblUnpublishedProductions.Anchor = AnchorStyles.None;
            lblUnpublishedProductions.Font = new Font("Shabnam Medium FD", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblUnpublishedProductions.ForeColor = Color.FromArgb(40, 52, 70);
            lblUnpublishedProductions.Location = new Point(-19, 19);
            lblUnpublishedProductions.Name = "lblUnpublishedProductions";
            lblUnpublishedProductions.Size = new Size(188, 50);
            lblUnpublishedProductions.TabIndex = 0;
            lblUnpublishedProductions.Text = "تعداد تولیدات منتشر نشده";
            lblUnpublishedProductions.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cardInProgress
            // 
            cardInProgress.BackColor = Color.White;
            cardInProgress.BorderStyle = BorderStyle.FixedSingle;
            cardInProgress.Controls.Add(lblInProgressCount);
            cardInProgress.Controls.Add(lblInProgressTitle);
            cardInProgress.Dock = DockStyle.Fill;
            cardInProgress.Location = new Point(346, 175);
            cardInProgress.Margin = new Padding(7);
            cardInProgress.Name = "cardInProgress";
            cardInProgress.Size = new Size(153, 150);
            cardInProgress.TabIndex = 9;
            // 
            // lblInProgressCount
            // 
            lblInProgressCount.Anchor = AnchorStyles.None;
            lblInProgressCount.Font = new Font("B Yekan", 11F);
            lblInProgressCount.ForeColor = Color.FromArgb(40, 52, 70);
            lblInProgressCount.Location = new Point(-11, 80);
            lblInProgressCount.Name = "lblInProgressCount";
            lblInProgressCount.Size = new Size(173, 50);
            lblInProgressCount.TabIndex = 2;
            lblInProgressCount.Text = "0";
            lblInProgressCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInProgressTitle
            // 
            lblInProgressTitle.Anchor = AnchorStyles.None;
            lblInProgressTitle.Font = new Font("B Yekan", 10F);
            lblInProgressTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblInProgressTitle.Location = new Point(-11, 20);
            lblInProgressTitle.Name = "lblInProgressTitle";
            lblInProgressTitle.Size = new Size(173, 50);
            lblInProgressTitle.TabIndex = 1;
            lblInProgressTitle.Text = "در حال تولید";
            lblInProgressTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDashbordContent
            // 
            pnlDashbordContent.BackColor = Color.FromArgb(243, 246, 250);
            pnlDashbordContent.Controls.Add(tblDashbordPanel);
            pnlDashbordContent.Dock = DockStyle.Fill;
            pnlDashbordContent.Location = new Point(0, 80);
            pnlDashbordContent.Margin = new Padding(0);
            pnlDashbordContent.Name = "pnlDashbordContent";
            pnlDashbordContent.Size = new Size(677, 500);
            pnlDashbordContent.TabIndex = 10;
            // 
            // tblDashbordPanel
            // 
            tblDashbordPanel.BackColor = Color.White;
            tblDashbordPanel.ColumnCount = 4;
            tblDashbordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblDashbordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblDashbordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblDashbordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblDashbordPanel.Controls.Add(cardPublications, 0, 2);
            tblDashbordPanel.Controls.Add(cardProductions, 0, 1);
            tblDashbordPanel.Controls.Add(cardContents, 0, 0);
            tblDashbordPanel.Controls.Add(pnlUnproducedcontent, 1, 0);
            tblDashbordPanel.Controls.Add(cardInProgress, 1, 1);
            tblDashbordPanel.Controls.Add(cardUnpublishedProductionsCount, 1, 2);
            tblDashbordPanel.Controls.Add(activityPanel, 2, 0);
            tblDashbordPanel.Dock = DockStyle.Fill;
            tblDashbordPanel.Location = new Point(0, 0);
            tblDashbordPanel.Name = "tblDashbordPanel";
            tblDashbordPanel.Padding = new Padding(4);
            tblDashbordPanel.RowCount = 3;
            tblDashbordPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            tblDashbordPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tblDashbordPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tblDashbordPanel.Size = new Size(677, 500);
            tblDashbordPanel.TabIndex = 10;
            // 
            // pnlUnproducedcontent
            // 
            pnlUnproducedcontent.BackColor = Color.White;
            pnlUnproducedcontent.BorderStyle = BorderStyle.FixedSingle;
            pnlUnproducedcontent.Controls.Add(lblUnproducedcontentCount);
            pnlUnproducedcontent.Controls.Add(lblUnproducedcontent);
            pnlUnproducedcontent.Dock = DockStyle.Fill;
            pnlUnproducedcontent.Location = new Point(346, 11);
            pnlUnproducedcontent.Margin = new Padding(7);
            pnlUnproducedcontent.Name = "pnlUnproducedcontent";
            pnlUnproducedcontent.Size = new Size(153, 150);
            pnlUnproducedcontent.TabIndex = 6;
            // 
            // lblUnproducedcontentCount
            // 
            lblUnproducedcontentCount.Anchor = AnchorStyles.None;
            lblUnproducedcontentCount.Font = new Font("B Yekan", 11F);
            lblUnproducedcontentCount.ForeColor = Color.FromArgb(40, 52, 70);
            lblUnproducedcontentCount.Location = new Point(-11, 79);
            lblUnproducedcontentCount.Name = "lblUnproducedcontentCount";
            lblUnproducedcontentCount.Size = new Size(173, 50);
            lblUnproducedcontentCount.TabIndex = 1;
            lblUnproducedcontentCount.Text = "0";
            lblUnproducedcontentCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUnproducedcontent
            // 
            lblUnproducedcontent.Anchor = AnchorStyles.None;
            lblUnproducedcontent.Font = new Font("B Yekan", 10F);
            lblUnproducedcontent.ForeColor = Color.FromArgb(40, 52, 70);
            lblUnproducedcontent.Location = new Point(-11, 20);
            lblUnproducedcontent.Name = "lblUnproducedcontent";
            lblUnproducedcontent.Size = new Size(173, 50);
            lblUnproducedcontent.TabIndex = 0;
            lblUnproducedcontent.Text = "تعداد محتوای تولید نشده";
            lblUnproducedcontent.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(pnlDashbordContent);
            Controls.Add(pnlTitle);
            Font = new Font("B Yekan", 9F);
            Name = "DashboardPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(677, 580);
            activityPanel.ResumeLayout(false);
            tbllogLayoutPanel.ResumeLayout(false);
            pnlTitle.ResumeLayout(false);
            pnlTitle.PerformLayout();
            cardContents.ResumeLayout(false);
            cardProductions.ResumeLayout(false);
            cardPublications.ResumeLayout(false);
            cardUnpublishedProductionsCount.ResumeLayout(false);
            cardInProgress.ResumeLayout(false);
            pnlDashbordContent.ResumeLayout(false);
            tblDashbordPanel.ResumeLayout(false);
            pnlUnproducedcontent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel activityPanel;
        private Label lblActivityDescription;
        private Label lblActivityTitle;
        private Panel pnlTitle;
        private Label lblPageDescription;
        private Label lblPageTitle;
        private Panel cardContents;
        private Label lblContentsCount;
        private Label lblContentsTitle;
        private Panel cardProductions;
        private Label lblProductionsCount;
        private Label lblProductionsTitle;
        private Panel cardPublications;
        private Label lblPublicationsCount;
        private Label lblPublicationsTitle;
        private Panel cardUnpublishedProductionsCount;
        private Label lblUnpublishedProductionsCount;
        private Label lblUnpublishedProductions;
        private Panel cardInProgress;
        private Label lblInProgressCount;
        private Label lblInProgressTitle;
        private Panel pnlDashbordContent;
        private Panel pnlUnproducedcontent;
        private Label lblUnproducedcontentCount;
        private Label lblUnproducedcontent;
        private TableLayoutPanel tblDashbordPanel;
        private TableLayoutPanel tbllogLayoutPanel;
    }
}
