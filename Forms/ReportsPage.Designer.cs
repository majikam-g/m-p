namespace Chanel_Reports.Forms
{
    partial class ReportsPage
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlReportType = new Panel();
            cmbReportType = new ComboBox();
            lblReportType = new Label();
            btnExportExcel = new Button();
            btnShowReport = new Button();
            dtpToDate = new DateTimePicker();
            lblToDate = new Label();
            lblFromDate = new Label();
            lblBranch = new Label();
            lblContentProducer = new Label();
            lblProducer = new Label();
            cmbBranch = new ComboBox();
            cmbContentProducer = new ComboBox();
            lblSubTopic = new Label();
            cmbProducer = new ComboBox();
            lblMainTopic = new Label();
            cmbSubTopic = new ComboBox();
            cmbMainTopic = new ComboBox();
            chkOnlySupplied = new CheckBox();
            dgvReport = new DataGridView();
            pnlReportHeader = new Panel();
            lblReportTitle = new Label();
            pnlContentReport = new Panel();
            pnlCreport = new Panel();
            tlpReport = new TableLayoutPanel();
            tlpReportType = new TableLayoutPanel();
            panel1 = new Panel();
            gbDateFilter = new GroupBox();
            rbDeliveryDate = new RadioButton();
            rbProductionDate = new RadioButton();
            tplFilters = new TableLayoutPanel();
            pnlSubTopic = new Panel();
            pnlMainTopic = new Panel();
            pnlFormat = new Panel();
            cmbFormat = new ComboBox();
            lblFormat = new Label();
            pnlBranche = new Panel();
            pnlProduction = new Panel();
            pnlFromDate = new Panel();
            dtpFromDate = new DateTimePicker();
            pnlContentProducer = new Panel();
            pnlToDate = new Panel();
            panel7 = new Panel();
            pnlReportType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            pnlReportHeader.SuspendLayout();
            pnlContentReport.SuspendLayout();
            pnlCreport.SuspendLayout();
            tlpReport.SuspendLayout();
            tlpReportType.SuspendLayout();
            panel1.SuspendLayout();
            gbDateFilter.SuspendLayout();
            tplFilters.SuspendLayout();
            pnlSubTopic.SuspendLayout();
            pnlMainTopic.SuspendLayout();
            pnlFormat.SuspendLayout();
            pnlBranche.SuspendLayout();
            pnlProduction.SuspendLayout();
            pnlFromDate.SuspendLayout();
            pnlContentProducer.SuspendLayout();
            pnlToDate.SuspendLayout();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // pnlReportType
            // 
            pnlReportType.Controls.Add(cmbReportType);
            pnlReportType.Controls.Add(lblReportType);
            pnlReportType.Dock = DockStyle.Fill;
            pnlReportType.Location = new Point(665, 3);
            pnlReportType.Name = "pnlReportType";
            pnlReportType.Padding = new Padding(15, 0, 0, 0);
            pnlReportType.Size = new Size(224, 63);
            pnlReportType.TabIndex = 0;
            // 
            // cmbReportType
            // 
            cmbReportType.Dock = DockStyle.Top;
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.FormattingEnabled = true;
            cmbReportType.IntegralHeight = false;
            cmbReportType.ItemHeight = 18;
            cmbReportType.Location = new Point(15, 18);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(209, 26);
            cmbReportType.TabIndex = 0;
            // 
            // lblReportType
            // 
            lblReportType.AutoSize = true;
            lblReportType.Dock = DockStyle.Top;
            lblReportType.Location = new Point(15, 0);
            lblReportType.Name = "lblReportType";
            lblReportType.Size = new Size(78, 18);
            lblReportType.TabIndex = 3;
            lblReportType.Text = "گزارش براساس";
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(10, 12);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(140, 40);
            btnExportExcel.TabIndex = 5;
            btnExportExcel.Text = "خروجی اکسل";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnShowReport
            // 
            btnShowReport.Location = new Point(10, 17);
            btnShowReport.Name = "btnShowReport";
            btnShowReport.Size = new Size(140, 40);
            btnShowReport.TabIndex = 5;
            btnShowReport.Text = "نمایش گزارش";
            btnShowReport.UseVisualStyleBackColor = true;
            // 
            // dtpToDate
            // 
            dtpToDate.Dock = DockStyle.Top;
            dtpToDate.Location = new Point(10, 18);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.ShowCheckBox = true;
            dtpToDate.Size = new Size(271, 26);
            dtpToDate.TabIndex = 4;
            // 
            // lblToDate
            // 
            lblToDate.Dock = DockStyle.Top;
            lblToDate.Location = new Point(10, 0);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(271, 18);
            lblToDate.TabIndex = 2;
            lblToDate.Text = "تا تاریخ";
            // 
            // lblFromDate
            // 
            lblFromDate.Dock = DockStyle.Top;
            lblFromDate.Location = new Point(10, 0);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(271, 18);
            lblFromDate.TabIndex = 2;
            lblFromDate.Text = "از تاریخ";
            // 
            // lblBranch
            // 
            lblBranch.AutoSize = true;
            lblBranch.Dock = DockStyle.Top;
            lblBranch.Location = new Point(10, 0);
            lblBranch.Name = "lblBranch";
            lblBranch.Size = new Size(32, 18);
            lblBranch.TabIndex = 2;
            lblBranch.Text = "شعبه";
            // 
            // lblContentProducer
            // 
            lblContentProducer.AutoSize = true;
            lblContentProducer.Dock = DockStyle.Top;
            lblContentProducer.Location = new Point(10, 0);
            lblContentProducer.Name = "lblContentProducer";
            lblContentProducer.Size = new Size(81, 18);
            lblContentProducer.TabIndex = 2;
            lblContentProducer.Text = "تهیه کننده محتوا";
            // 
            // lblProducer
            // 
            lblProducer.AutoSize = true;
            lblProducer.Dock = DockStyle.Top;
            lblProducer.Location = new Point(10, 0);
            lblProducer.Name = "lblProducer";
            lblProducer.Size = new Size(56, 18);
            lblProducer.TabIndex = 2;
            lblProducer.Text = "تولیدکننده";
            // 
            // cmbBranch
            // 
            cmbBranch.Dock = DockStyle.Top;
            cmbBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBranch.FormattingEnabled = true;
            cmbBranch.Location = new Point(10, 18);
            cmbBranch.Name = "cmbBranch";
            cmbBranch.Size = new Size(272, 26);
            cmbBranch.TabIndex = 1;
            // 
            // cmbContentProducer
            // 
            cmbContentProducer.Dock = DockStyle.Top;
            cmbContentProducer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContentProducer.FormattingEnabled = true;
            cmbContentProducer.Location = new Point(10, 18);
            cmbContentProducer.Name = "cmbContentProducer";
            cmbContentProducer.Size = new Size(281, 26);
            cmbContentProducer.TabIndex = 1;
            // 
            // lblSubTopic
            // 
            lblSubTopic.AutoSize = true;
            lblSubTopic.Dock = DockStyle.Top;
            lblSubTopic.Location = new Point(10, 0);
            lblSubTopic.Name = "lblSubTopic";
            lblSubTopic.Size = new Size(64, 18);
            lblSubTopic.TabIndex = 2;
            lblSubTopic.Text = "موضوع فرعی";
            // 
            // cmbProducer
            // 
            cmbProducer.Dock = DockStyle.Top;
            cmbProducer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducer.FormattingEnabled = true;
            cmbProducer.Location = new Point(10, 18);
            cmbProducer.Name = "cmbProducer";
            cmbProducer.Size = new Size(271, 26);
            cmbProducer.TabIndex = 1;
            // 
            // lblMainTopic
            // 
            lblMainTopic.AutoSize = true;
            lblMainTopic.Dock = DockStyle.Top;
            lblMainTopic.Location = new Point(10, 0);
            lblMainTopic.Name = "lblMainTopic";
            lblMainTopic.Size = new Size(65, 18);
            lblMainTopic.TabIndex = 2;
            lblMainTopic.Text = "موضوع اصلی";
            // 
            // cmbSubTopic
            // 
            cmbSubTopic.Dock = DockStyle.Top;
            cmbSubTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubTopic.FormattingEnabled = true;
            cmbSubTopic.Location = new Point(10, 18);
            cmbSubTopic.Name = "cmbSubTopic";
            cmbSubTopic.Size = new Size(271, 26);
            cmbSubTopic.TabIndex = 1;
            // 
            // cmbMainTopic
            // 
            cmbMainTopic.Dock = DockStyle.Top;
            cmbMainTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMainTopic.FormattingEnabled = true;
            cmbMainTopic.Location = new Point(10, 18);
            cmbMainTopic.Name = "cmbMainTopic";
            cmbMainTopic.Size = new Size(281, 26);
            cmbMainTopic.TabIndex = 1;
            // 
            // chkOnlySupplied
            // 
            chkOnlySupplied.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkOnlySupplied.AutoSize = true;
            chkOnlySupplied.Location = new Point(549, 20);
            chkOnlySupplied.Name = "chkOnlySupplied";
            chkOnlySupplied.Size = new Size(93, 22);
            chkOnlySupplied.TabIndex = 3;
            chkOnlySupplied.Text = "فقط آثار تأمینی";
            chkOnlySupplied.UseVisualStyleBackColor = true;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(3, 278);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(892, 289);
            dgvReport.TabIndex = 2;
            // 
            // pnlReportHeader
            // 
            pnlReportHeader.Controls.Add(lblReportTitle);
            pnlReportHeader.Dock = DockStyle.Top;
            pnlReportHeader.Location = new Point(0, 0);
            pnlReportHeader.Name = "pnlReportHeader";
            pnlReportHeader.Size = new Size(938, 61);
            pnlReportHeader.TabIndex = 3;
            // 
            // lblReportTitle
            // 
            lblReportTitle.AutoSize = true;
            lblReportTitle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            lblReportTitle.Location = new Point(722, 19);
            lblReportTitle.Name = "lblReportTitle";
            lblReportTitle.Size = new Size(46, 15);
            lblReportTitle.TabIndex = 0;
            lblReportTitle.Text = "گزارشات";
            // 
            // pnlContentReport
            // 
            pnlContentReport.BackColor = Color.Gainsboro;
            pnlContentReport.Controls.Add(pnlCreport);
            pnlContentReport.Dock = DockStyle.Fill;
            pnlContentReport.Location = new Point(0, 61);
            pnlContentReport.Name = "pnlContentReport";
            pnlContentReport.Size = new Size(938, 595);
            pnlContentReport.TabIndex = 4;
            // 
            // pnlCreport
            // 
            pnlCreport.BackColor = Color.White;
            pnlCreport.Controls.Add(tlpReport);
            pnlCreport.Dock = DockStyle.Fill;
            pnlCreport.Location = new Point(0, 0);
            pnlCreport.Name = "pnlCreport";
            pnlCreport.Padding = new Padding(20, 5, 20, 20);
            pnlCreport.Size = new Size(938, 595);
            pnlCreport.TabIndex = 3;
            // 
            // tlpReport
            // 
            tlpReport.ColumnCount = 1;
            tlpReport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReport.Controls.Add(dgvReport, 0, 2);
            tlpReport.Controls.Add(tlpReportType, 0, 0);
            tlpReport.Controls.Add(tplFilters, 0, 1);
            tlpReport.Dock = DockStyle.Fill;
            tlpReport.Location = new Point(20, 5);
            tlpReport.Name = "tlpReport";
            tlpReport.RowCount = 3;
            tlpReport.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
            tlpReport.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
            tlpReport.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReport.Size = new Size(898, 570);
            tlpReport.TabIndex = 3;
            // 
            // tlpReportType
            // 
            tlpReportType.ColumnCount = 2;
            tlpReportType.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            tlpReportType.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReportType.Controls.Add(pnlReportType, 0, 0);
            tlpReportType.Controls.Add(panel1, 1, 0);
            tlpReportType.Dock = DockStyle.Fill;
            tlpReportType.Location = new Point(3, 3);
            tlpReportType.Name = "tlpReportType";
            tlpReportType.RowCount = 1;
            tlpReportType.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportType.Size = new Size(892, 69);
            tlpReportType.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(gbDateFilter);
            panel1.Controls.Add(btnExportExcel);
            panel1.Controls.Add(chkOnlySupplied);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(656, 63);
            panel1.TabIndex = 1;
            // 
            // gbDateFilter
            // 
            gbDateFilter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            gbDateFilter.Controls.Add(rbDeliveryDate);
            gbDateFilter.Controls.Add(rbProductionDate);
            gbDateFilter.Location = new Point(331, 3);
            gbDateFilter.Name = "gbDateFilter";
            gbDateFilter.Size = new Size(212, 57);
            gbDateFilter.TabIndex = 7;
            gbDateFilter.TabStop = false;
            gbDateFilter.Text = "فیلتر براساس";
            // 
            // rbDeliveryDate
            // 
            rbDeliveryDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rbDeliveryDate.AutoSize = true;
            rbDeliveryDate.Location = new Point(10, 29);
            rbDeliveryDate.Name = "rbDeliveryDate";
            rbDeliveryDate.Size = new Size(116, 22);
            rbDeliveryDate.TabIndex = 7;
            rbDeliveryDate.TabStop = true;
            rbDeliveryDate.Text = "تحویل به تولیدکننده";
            rbDeliveryDate.UseVisualStyleBackColor = true;
            // 
            // rbProductionDate
            // 
            rbProductionDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rbProductionDate.AutoSize = true;
            rbProductionDate.Checked = true;
            rbProductionDate.Location = new Point(132, 29);
            rbProductionDate.Name = "rbProductionDate";
            rbProductionDate.Size = new Size(74, 22);
            rbProductionDate.TabIndex = 6;
            rbProductionDate.TabStop = true;
            rbProductionDate.Text = "تاریخ تولید";
            rbProductionDate.UseVisualStyleBackColor = true;
            // 
            // tplFilters
            // 
            tplFilters.ColumnCount = 3;
            tplFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tplFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tplFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tplFilters.Controls.Add(pnlSubTopic, 1, 0);
            tplFilters.Controls.Add(pnlMainTopic, 0, 0);
            tplFilters.Controls.Add(pnlFormat, 2, 0);
            tplFilters.Controls.Add(pnlBranche, 2, 1);
            tplFilters.Controls.Add(pnlProduction, 1, 1);
            tplFilters.Controls.Add(pnlFromDate, 0, 2);
            tplFilters.Controls.Add(pnlContentProducer, 0, 1);
            tplFilters.Controls.Add(pnlToDate, 1, 2);
            tplFilters.Controls.Add(panel7, 2, 2);
            tplFilters.Dock = DockStyle.Fill;
            tplFilters.Location = new Point(3, 78);
            tplFilters.Name = "tplFilters";
            tplFilters.RowCount = 3;
            tplFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tplFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tplFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tplFilters.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tplFilters.Size = new Size(892, 194);
            tplFilters.TabIndex = 6;
            // 
            // pnlSubTopic
            // 
            pnlSubTopic.Controls.Add(cmbSubTopic);
            pnlSubTopic.Controls.Add(lblSubTopic);
            pnlSubTopic.Dock = DockStyle.Fill;
            pnlSubTopic.Location = new Point(301, 3);
            pnlSubTopic.Name = "pnlSubTopic";
            pnlSubTopic.Padding = new Padding(10, 0, 10, 0);
            pnlSubTopic.Size = new Size(291, 58);
            pnlSubTopic.TabIndex = 1;
            // 
            // pnlMainTopic
            // 
            pnlMainTopic.Controls.Add(cmbMainTopic);
            pnlMainTopic.Controls.Add(lblMainTopic);
            pnlMainTopic.Dock = DockStyle.Fill;
            pnlMainTopic.Location = new Point(598, 3);
            pnlMainTopic.Name = "pnlMainTopic";
            pnlMainTopic.Padding = new Padding(10, 0, 0, 0);
            pnlMainTopic.Size = new Size(291, 58);
            pnlMainTopic.TabIndex = 0;
            // 
            // pnlFormat
            // 
            pnlFormat.Controls.Add(cmbFormat);
            pnlFormat.Controls.Add(lblFormat);
            pnlFormat.Dock = DockStyle.Fill;
            pnlFormat.Location = new Point(3, 3);
            pnlFormat.Name = "pnlFormat";
            pnlFormat.Padding = new Padding(10, 0, 10, 0);
            pnlFormat.Size = new Size(292, 58);
            pnlFormat.TabIndex = 5;
            // 
            // cmbFormat
            // 
            cmbFormat.Dock = DockStyle.Top;
            cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormat.FormattingEnabled = true;
            cmbFormat.Location = new Point(10, 18);
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Size = new Size(272, 26);
            cmbFormat.TabIndex = 2;
            // 
            // lblFormat
            // 
            lblFormat.AutoSize = true;
            lblFormat.Dock = DockStyle.Top;
            lblFormat.Location = new Point(10, 0);
            lblFormat.Name = "lblFormat";
            lblFormat.Size = new Size(29, 18);
            lblFormat.TabIndex = 3;
            lblFormat.Text = "قالب";
            // 
            // pnlBranche
            // 
            pnlBranche.Controls.Add(cmbBranch);
            pnlBranche.Controls.Add(lblBranch);
            pnlBranche.Dock = DockStyle.Fill;
            pnlBranche.Location = new Point(3, 67);
            pnlBranche.Name = "pnlBranche";
            pnlBranche.Padding = new Padding(10, 0, 10, 0);
            pnlBranche.Size = new Size(292, 58);
            pnlBranche.TabIndex = 4;
            // 
            // pnlProduction
            // 
            pnlProduction.Controls.Add(cmbProducer);
            pnlProduction.Controls.Add(lblProducer);
            pnlProduction.Dock = DockStyle.Fill;
            pnlProduction.Location = new Point(301, 67);
            pnlProduction.Name = "pnlProduction";
            pnlProduction.Padding = new Padding(10, 0, 10, 0);
            pnlProduction.Size = new Size(291, 58);
            pnlProduction.TabIndex = 2;
            // 
            // pnlFromDate
            // 
            pnlFromDate.Controls.Add(dtpFromDate);
            pnlFromDate.Controls.Add(lblFromDate);
            pnlFromDate.Dock = DockStyle.Fill;
            pnlFromDate.Location = new Point(598, 131);
            pnlFromDate.Name = "pnlFromDate";
            pnlFromDate.Padding = new Padding(10, 0, 10, 0);
            pnlFromDate.Size = new Size(291, 60);
            pnlFromDate.TabIndex = 6;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Dock = DockStyle.Top;
            dtpFromDate.Location = new Point(10, 18);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.ShowCheckBox = true;
            dtpFromDate.Size = new Size(271, 26);
            dtpFromDate.TabIndex = 5;
            // 
            // pnlContentProducer
            // 
            pnlContentProducer.Controls.Add(cmbContentProducer);
            pnlContentProducer.Controls.Add(lblContentProducer);
            pnlContentProducer.Dock = DockStyle.Fill;
            pnlContentProducer.Location = new Point(598, 67);
            pnlContentProducer.Name = "pnlContentProducer";
            pnlContentProducer.Padding = new Padding(10, 0, 0, 0);
            pnlContentProducer.Size = new Size(291, 58);
            pnlContentProducer.TabIndex = 3;
            // 
            // pnlToDate
            // 
            pnlToDate.Controls.Add(dtpToDate);
            pnlToDate.Controls.Add(lblToDate);
            pnlToDate.Dock = DockStyle.Fill;
            pnlToDate.Location = new Point(301, 131);
            pnlToDate.Name = "pnlToDate";
            pnlToDate.Padding = new Padding(10, 0, 10, 0);
            pnlToDate.Size = new Size(291, 60);
            pnlToDate.TabIndex = 12;
            // 
            // panel7
            // 
            panel7.Controls.Add(btnShowReport);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(3, 131);
            panel7.Name = "panel7";
            panel7.Padding = new Padding(10, 0, 10, 0);
            panel7.Size = new Size(292, 60);
            panel7.TabIndex = 9;
            // 
            // ReportsPage
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlContentReport);
            Controls.Add(pnlReportHeader);
            Font = new Font("B Yekan", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ReportsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(938, 656);
            pnlReportType.ResumeLayout(false);
            pnlReportType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            pnlReportHeader.ResumeLayout(false);
            pnlReportHeader.PerformLayout();
            pnlContentReport.ResumeLayout(false);
            pnlCreport.ResumeLayout(false);
            tlpReport.ResumeLayout(false);
            tlpReportType.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            gbDateFilter.ResumeLayout(false);
            gbDateFilter.PerformLayout();
            tplFilters.ResumeLayout(false);
            pnlSubTopic.ResumeLayout(false);
            pnlSubTopic.PerformLayout();
            pnlMainTopic.ResumeLayout(false);
            pnlMainTopic.PerformLayout();
            pnlFormat.ResumeLayout(false);
            pnlFormat.PerformLayout();
            pnlBranche.ResumeLayout(false);
            pnlBranche.PerformLayout();
            pnlProduction.ResumeLayout(false);
            pnlProduction.PerformLayout();
            pnlFromDate.ResumeLayout(false);
            pnlContentProducer.ResumeLayout(false);
            pnlContentProducer.PerformLayout();
            pnlToDate.ResumeLayout(false);
            panel7.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlReportType;
        private ComboBox cmbReportType;
        private Label lblProducer;
        private Label lblSubTopic;
        private ComboBox cmbProducer;
        private Label lblMainTopic;
        private ComboBox cmbSubTopic;
        private ComboBox cmbMainTopic;
        private Label lblContentProducer;
        private ComboBox cmbContentProducer;
        private Label lblBranch;
        private ComboBox cmbBranch;
        private CheckBox chkOnlySupplied;
        private DateTimePicker dtpToDate;
        private Label lblToDate;
        private Label lblFromDate;
        private Button btnExportExcel;
        private Button btnShowReport;
        private DataGridView dgvReport;
        private Label lblReportType;
        private Panel pnlReportHeader;
        private Label lblReportTitle;
        private Panel pnlContentReport;
        private Panel pnlCreport;
        private TableLayoutPanel tlpReport;
        private TableLayoutPanel tlpReportType;
        private TableLayoutPanel tplFilters;
        private Panel pnlContentProducer;
        private Panel pnlProduction;
        private Panel pnlSubTopic;
        private Panel pnlMainTopic;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Panel pnlFromDate;
        private Panel pnlFormat;
        private Panel pnlBranche;
        private Label lblFormat;
        private ComboBox cmbFormat;
        private Panel pnlToDate;
        private Panel panel1;
        private DateTimePicker dtpFromDate;
        private RadioButton rbProductionDate;
        private GroupBox gbDateFilter;
        private RadioButton rbDeliveryDate;
    }
}