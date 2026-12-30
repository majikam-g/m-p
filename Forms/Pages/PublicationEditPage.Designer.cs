namespace Chanel_Reports.Forms.Pages
{
    partial class PublicationEditPage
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
            sourceTypePanel = new Panel();
            rdoAcquired = new RadioButton();
            rdoOwnProduction = new RadioButton();
            lblSourceType = new Label();
            pnlownProductionPanel = new Panel();
            tlpownProduction = new TableLayoutPanel();
            panel10 = new Panel();
            cmbProduction = new ComboBox();
            lblProduction = new Label();
            gBoxproductionInfo = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel11 = new Panel();
            txtOwnQuantity = new TextBox();
            lblOwnQuantity = new Label();
            panel9 = new Panel();
            txtOwnFormat = new TextBox();
            lblOwnFormat = new Label();
            panel8 = new Panel();
            txtOwnSubTopic = new TextBox();
            lblOwnSubTopic = new Label();
            panel7 = new Panel();
            txtOwnMainTopic = new TextBox();
            lblOwnMainTopic = new Label();
            panel6 = new Panel();
            txtOwnTitle = new TextBox();
            lblOwnTitle = new Label();
            pnlacquiredWorkPanel = new Panel();
            tlpacquired = new TableLayoutPanel();
            panel17 = new Panel();
            panel16 = new Panel();
            pnlAcquiredDuration = new Panel();
            tableLayoutPanel4 = new TableLayoutPanel();
            panel3 = new Panel();
            nudAcquiredMinutes = new NumericUpDown();
            lblAcquiredMinutes = new Label();
            panel2 = new Panel();
            nudAcquiredSeconds = new NumericUpDown();
            lblAcquiredSeconds = new Label();
            pnlAcquiredCount = new Panel();
            tableLayoutPanel6 = new TableLayoutPanel();
            panel23 = new Panel();
            nudAcquiredCount = new NumericUpDown();
            lblAcquiredCount = new Label();
            panel15 = new Panel();
            cmbProductionFormat = new ComboBox();
            lblProductionFormat = new Label();
            panel13 = new Panel();
            cmbMainTopic = new ComboBox();
            lblMainTopic = new Label();
            panel12 = new Panel();
            txtAcquiredTitle = new TextBox();
            lblAcquiredTitle = new Label();
            panel14 = new Panel();
            cmbSubTopic = new ComboBox();
            lblSubTopic = new Label();
            publicationInfoPanel = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel21 = new Panel();
            txtPublicationDescription = new TextBox();
            lblPublicationDescription = new Label();
            panel20 = new Panel();
            txtPublicationLink = new TextBox();
            lblPublicationLink = new Label();
            panel19 = new Panel();
            tableLayoutPanel5 = new TableLayoutPanel();
            dtpPublicationDate = new DateTimePicker();
            lblPublicationDate = new Label();
            panel18 = new Panel();
            txtPublicationTitle = new TextBox();
            lblPublicationTitle = new Label();
            btnCancelPublication = new Button();
            btnSavePublication = new Button();
            pnlcontentpublication = new Panel();
            tlpPublicationInfo = new TableLayoutPanel();
            panel5 = new Panel();
            panel4 = new Panel();
            pnlVisible = new Panel();
            panel1 = new Panel();
            editHeaderPanel.SuspendLayout();
            sourceTypePanel.SuspendLayout();
            pnlownProductionPanel.SuspendLayout();
            tlpownProduction.SuspendLayout();
            panel10.SuspendLayout();
            gBoxproductionInfo.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel11.SuspendLayout();
            panel9.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            pnlacquiredWorkPanel.SuspendLayout();
            tlpacquired.SuspendLayout();
            panel16.SuspendLayout();
            pnlAcquiredDuration.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAcquiredMinutes).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAcquiredSeconds).BeginInit();
            pnlAcquiredCount.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            panel23.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAcquiredCount).BeginInit();
            panel15.SuspendLayout();
            panel13.SuspendLayout();
            panel12.SuspendLayout();
            panel14.SuspendLayout();
            publicationInfoPanel.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel21.SuspendLayout();
            panel20.SuspendLayout();
            panel19.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel18.SuspendLayout();
            pnlcontentpublication.SuspendLayout();
            tlpPublicationInfo.SuspendLayout();
            panel5.SuspendLayout();
            pnlVisible.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // editHeaderPanel
            // 
            editHeaderPanel.Controls.Add(lblEditTitle);
            editHeaderPanel.Dock = DockStyle.Top;
            editHeaderPanel.Location = new Point(0, 0);
            editHeaderPanel.Name = "editHeaderPanel";
            editHeaderPanel.Size = new Size(1000, 65);
            editHeaderPanel.TabIndex = 0;
            // 
            // lblEditTitle
            // 
            lblEditTitle.AutoSize = true;
            lblEditTitle.Location = new Point(549, 17);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(92, 15);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "ثبت یا ویرایش انتشار";
            // 
            // sourceTypePanel
            // 
            sourceTypePanel.BackColor = Color.White;
            tlpPublicationInfo.SetColumnSpan(sourceTypePanel, 3);
            sourceTypePanel.Controls.Add(rdoAcquired);
            sourceTypePanel.Controls.Add(rdoOwnProduction);
            sourceTypePanel.Controls.Add(lblSourceType);
            sourceTypePanel.Dock = DockStyle.Fill;
            sourceTypePanel.Location = new Point(3, 3);
            sourceTypePanel.Name = "sourceTypePanel";
            sourceTypePanel.Padding = new Padding(0, 0, 15, 0);
            sourceTypePanel.Size = new Size(954, 54);
            sourceTypePanel.TabIndex = 1;
            // 
            // rdoAcquired
            // 
            rdoAcquired.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoAcquired.AutoSize = true;
            rdoAcquired.Location = new Point(757, 25);
            rdoAcquired.Name = "rdoAcquired";
            rdoAcquired.Size = new Size(49, 19);
            rdoAcquired.TabIndex = 2;
            rdoAcquired.TabStop = true;
            rdoAcquired.Text = "تأمینی";
            rdoAcquired.UseVisualStyleBackColor = true;
            // 
            // rdoOwnProduction
            // 
            rdoOwnProduction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoOwnProduction.AutoSize = true;
            rdoOwnProduction.Checked = true;
            rdoOwnProduction.Location = new Point(830, 25);
            rdoOwnProduction.Name = "rdoOwnProduction";
            rdoOwnProduction.Size = new Size(51, 19);
            rdoOwnProduction.TabIndex = 1;
            rdoOwnProduction.TabStop = true;
            rdoOwnProduction.Text = "تولیدی";
            rdoOwnProduction.UseVisualStyleBackColor = true;
            // 
            // lblSourceType
            // 
            lblSourceType.AutoSize = true;
            lblSourceType.Dock = DockStyle.Top;
            lblSourceType.Location = new Point(0, 0);
            lblSourceType.Name = "lblSourceType";
            lblSourceType.Size = new Size(41, 15);
            lblSourceType.TabIndex = 0;
            lblSourceType.Text = "نوع منبع";
            // 
            // pnlownProductionPanel
            // 
            pnlownProductionPanel.Controls.Add(tlpownProduction);
            pnlownProductionPanel.Dock = DockStyle.Fill;
            pnlownProductionPanel.Location = new Point(0, 0);
            pnlownProductionPanel.Name = "pnlownProductionPanel";
            pnlownProductionPanel.Size = new Size(954, 179);
            pnlownProductionPanel.TabIndex = 2;
            // 
            // tlpownProduction
            // 
            tlpownProduction.ColumnCount = 2;
            tlpownProduction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpownProduction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpownProduction.Controls.Add(panel10, 0, 0);
            tlpownProduction.Controls.Add(gBoxproductionInfo, 0, 1);
            tlpownProduction.Dock = DockStyle.Fill;
            tlpownProduction.Location = new Point(0, 0);
            tlpownProduction.Name = "tlpownProduction";
            tlpownProduction.RowCount = 2;
            tlpownProduction.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tlpownProduction.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlpownProduction.Size = new Size(954, 179);
            tlpownProduction.TabIndex = 6;
            // 
            // panel10
            // 
            panel10.Controls.Add(cmbProduction);
            panel10.Controls.Add(lblProduction);
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(480, 3);
            panel10.Name = "panel10";
            panel10.Size = new Size(471, 74);
            panel10.TabIndex = 5;
            // 
            // cmbProduction
            // 
            cmbProduction.Dock = DockStyle.Top;
            cmbProduction.FormattingEnabled = true;
            cmbProduction.Location = new Point(0, 15);
            cmbProduction.Name = "cmbProduction";
            cmbProduction.Size = new Size(471, 23);
            cmbProduction.TabIndex = 1;
            // 
            // lblProduction
            // 
            lblProduction.AutoSize = true;
            lblProduction.Dock = DockStyle.Top;
            lblProduction.Location = new Point(0, 0);
            lblProduction.Name = "lblProduction";
            lblProduction.Size = new Size(56, 15);
            lblProduction.TabIndex = 0;
            lblProduction.Text = "انتخاب تولید";
            // 
            // gBoxproductionInfo
            // 
            tlpownProduction.SetColumnSpan(gBoxproductionInfo, 2);
            gBoxproductionInfo.Controls.Add(tableLayoutPanel1);
            gBoxproductionInfo.Dock = DockStyle.Fill;
            gBoxproductionInfo.Location = new Point(3, 83);
            gBoxproductionInfo.Name = "gBoxproductionInfo";
            gBoxproductionInfo.Size = new Size(948, 93);
            gBoxproductionInfo.TabIndex = 4;
            gBoxproductionInfo.TabStop = false;
            gBoxproductionInfo.Text = "خلاصه اطلاعات تولید";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(panel11, 4, 0);
            tableLayoutPanel1.Controls.Add(panel9, 3, 0);
            tableLayoutPanel1.Controls.Add(panel8, 2, 0);
            tableLayoutPanel1.Controls.Add(panel7, 1, 0);
            tableLayoutPanel1.Controls.Add(panel6, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 17);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(942, 73);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel11
            // 
            panel11.Controls.Add(txtOwnQuantity);
            panel11.Controls.Add(lblOwnQuantity);
            panel11.Dock = DockStyle.Fill;
            panel11.Location = new Point(3, 3);
            panel11.Name = "panel11";
            panel11.Size = new Size(184, 108);
            panel11.TabIndex = 4;
            // 
            // txtOwnQuantity
            // 
            txtOwnQuantity.Dock = DockStyle.Top;
            txtOwnQuantity.Location = new Point(0, 15);
            txtOwnQuantity.Name = "txtOwnQuantity";
            txtOwnQuantity.ReadOnly = true;
            txtOwnQuantity.Size = new Size(184, 21);
            txtOwnQuantity.TabIndex = 2;
            // 
            // lblOwnQuantity
            // 
            lblOwnQuantity.AutoSize = true;
            lblOwnQuantity.Dock = DockStyle.Top;
            lblOwnQuantity.Location = new Point(0, 0);
            lblOwnQuantity.Name = "lblOwnQuantity";
            lblOwnQuantity.Size = new Size(29, 15);
            lblOwnQuantity.TabIndex = 4;
            lblOwnQuantity.Text = "مقدار";
            // 
            // panel9
            // 
            panel9.Controls.Add(txtOwnFormat);
            panel9.Controls.Add(lblOwnFormat);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(193, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(182, 108);
            panel9.TabIndex = 3;
            // 
            // txtOwnFormat
            // 
            txtOwnFormat.Dock = DockStyle.Top;
            txtOwnFormat.Location = new Point(0, 15);
            txtOwnFormat.Name = "txtOwnFormat";
            txtOwnFormat.ReadOnly = true;
            txtOwnFormat.Size = new Size(182, 21);
            txtOwnFormat.TabIndex = 2;
            // 
            // lblOwnFormat
            // 
            lblOwnFormat.AutoSize = true;
            lblOwnFormat.Dock = DockStyle.Top;
            lblOwnFormat.Location = new Point(0, 0);
            lblOwnFormat.Name = "lblOwnFormat";
            lblOwnFormat.Size = new Size(25, 15);
            lblOwnFormat.TabIndex = 5;
            lblOwnFormat.Text = "قالب";
            // 
            // panel8
            // 
            panel8.Controls.Add(txtOwnSubTopic);
            panel8.Controls.Add(lblOwnSubTopic);
            panel8.Dock = DockStyle.Fill;
            panel8.Location = new Point(381, 3);
            panel8.Name = "panel8";
            panel8.Size = new Size(182, 108);
            panel8.TabIndex = 2;
            // 
            // txtOwnSubTopic
            // 
            txtOwnSubTopic.Dock = DockStyle.Top;
            txtOwnSubTopic.Location = new Point(0, 15);
            txtOwnSubTopic.Name = "txtOwnSubTopic";
            txtOwnSubTopic.ReadOnly = true;
            txtOwnSubTopic.Size = new Size(182, 21);
            txtOwnSubTopic.TabIndex = 2;
            // 
            // lblOwnSubTopic
            // 
            lblOwnSubTopic.AutoSize = true;
            lblOwnSubTopic.Dock = DockStyle.Top;
            lblOwnSubTopic.Location = new Point(0, 0);
            lblOwnSubTopic.Name = "lblOwnSubTopic";
            lblOwnSubTopic.Size = new Size(65, 15);
            lblOwnSubTopic.TabIndex = 5;
            lblOwnSubTopic.Text = "موضوع فرعی";
            // 
            // panel7
            // 
            panel7.Controls.Add(txtOwnMainTopic);
            panel7.Controls.Add(lblOwnMainTopic);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(569, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(182, 108);
            panel7.TabIndex = 1;
            // 
            // txtOwnMainTopic
            // 
            txtOwnMainTopic.Dock = DockStyle.Top;
            txtOwnMainTopic.Location = new Point(0, 15);
            txtOwnMainTopic.Name = "txtOwnMainTopic";
            txtOwnMainTopic.ReadOnly = true;
            txtOwnMainTopic.Size = new Size(182, 21);
            txtOwnMainTopic.TabIndex = 2;
            // 
            // lblOwnMainTopic
            // 
            lblOwnMainTopic.AutoSize = true;
            lblOwnMainTopic.Dock = DockStyle.Top;
            lblOwnMainTopic.Location = new Point(0, 0);
            lblOwnMainTopic.Name = "lblOwnMainTopic";
            lblOwnMainTopic.Size = new Size(65, 15);
            lblOwnMainTopic.TabIndex = 5;
            lblOwnMainTopic.Text = "موضوع اصلی";
            // 
            // panel6
            // 
            panel6.Controls.Add(txtOwnTitle);
            panel6.Controls.Add(lblOwnTitle);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(757, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(182, 108);
            panel6.TabIndex = 0;
            // 
            // txtOwnTitle
            // 
            txtOwnTitle.Dock = DockStyle.Top;
            txtOwnTitle.Location = new Point(0, 15);
            txtOwnTitle.Name = "txtOwnTitle";
            txtOwnTitle.ReadOnly = true;
            txtOwnTitle.Size = new Size(182, 21);
            txtOwnTitle.TabIndex = 2;
            // 
            // lblOwnTitle
            // 
            lblOwnTitle.AutoSize = true;
            lblOwnTitle.Dock = DockStyle.Top;
            lblOwnTitle.Location = new Point(0, 0);
            lblOwnTitle.Name = "lblOwnTitle";
            lblOwnTitle.Size = new Size(31, 15);
            lblOwnTitle.TabIndex = 5;
            lblOwnTitle.Text = "عنوان";
            // 
            // pnlacquiredWorkPanel
            // 
            pnlacquiredWorkPanel.Controls.Add(tlpacquired);
            pnlacquiredWorkPanel.Dock = DockStyle.Fill;
            pnlacquiredWorkPanel.Location = new Point(0, 0);
            pnlacquiredWorkPanel.Name = "pnlacquiredWorkPanel";
            pnlacquiredWorkPanel.Size = new Size(954, 179);
            pnlacquiredWorkPanel.TabIndex = 4;
            // 
            // tlpacquired
            // 
            tlpacquired.BackColor = Color.White;
            tlpacquired.ColumnCount = 3;
            tlpacquired.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpacquired.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpacquired.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpacquired.Controls.Add(panel17, 2, 1);
            tlpacquired.Controls.Add(panel16, 1, 1);
            tlpacquired.Controls.Add(panel15, 0, 1);
            tlpacquired.Controls.Add(panel13, 1, 0);
            tlpacquired.Controls.Add(panel12, 0, 0);
            tlpacquired.Controls.Add(panel14, 2, 0);
            tlpacquired.Dock = DockStyle.Fill;
            tlpacquired.Location = new Point(0, 0);
            tlpacquired.Name = "tlpacquired";
            tlpacquired.RowCount = 2;
            tlpacquired.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpacquired.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpacquired.Size = new Size(954, 179);
            tlpacquired.TabIndex = 8;
            // 
            // panel17
            // 
            panel17.Dock = DockStyle.Fill;
            panel17.Location = new Point(3, 92);
            panel17.Name = "panel17";
            panel17.Size = new Size(312, 84);
            panel17.TabIndex = 4;
            // 
            // panel16
            // 
            panel16.Controls.Add(pnlAcquiredDuration);
            panel16.Controls.Add(pnlAcquiredCount);
            panel16.Dock = DockStyle.Fill;
            panel16.Location = new Point(321, 92);
            panel16.Name = "panel16";
            panel16.Size = new Size(312, 84);
            panel16.TabIndex = 3;
            // 
            // pnlAcquiredDuration
            // 
            pnlAcquiredDuration.Controls.Add(tableLayoutPanel4);
            pnlAcquiredDuration.Dock = DockStyle.Fill;
            pnlAcquiredDuration.Location = new Point(0, 0);
            pnlAcquiredDuration.Name = "pnlAcquiredDuration";
            pnlAcquiredDuration.Size = new Size(312, 84);
            pnlAcquiredDuration.TabIndex = 7;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(panel3, 1, 0);
            tableLayoutPanel4.Controls.Add(panel2, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel4.Size = new Size(312, 84);
            tableLayoutPanel4.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.Controls.Add(nudAcquiredMinutes);
            panel3.Controls.Add(lblAcquiredMinutes);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(15, 0, 10, 0);
            panel3.Size = new Size(150, 78);
            panel3.TabIndex = 1;
            // 
            // nudAcquiredMinutes
            // 
            nudAcquiredMinutes.Dock = DockStyle.Top;
            nudAcquiredMinutes.Location = new Point(15, 18);
            nudAcquiredMinutes.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAcquiredMinutes.Name = "nudAcquiredMinutes";
            nudAcquiredMinutes.Size = new Size(125, 21);
            nudAcquiredMinutes.TabIndex = 1;
            nudAcquiredMinutes.ThousandsSeparator = true;
            // 
            // lblAcquiredMinutes
            // 
            lblAcquiredMinutes.BackColor = Color.White;
            lblAcquiredMinutes.Dock = DockStyle.Top;
            lblAcquiredMinutes.ForeColor = Color.FromArgb(40, 52, 70);
            lblAcquiredMinutes.Location = new Point(15, 0);
            lblAcquiredMinutes.Name = "lblAcquiredMinutes";
            lblAcquiredMinutes.Size = new Size(125, 18);
            lblAcquiredMinutes.TabIndex = 0;
            lblAcquiredMinutes.Text = "دقیقه";
            // 
            // panel2
            // 
            panel2.Controls.Add(nudAcquiredSeconds);
            panel2.Controls.Add(lblAcquiredSeconds);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(159, 3);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10, 0, 15, 0);
            panel2.Size = new Size(150, 78);
            panel2.TabIndex = 0;
            // 
            // nudAcquiredSeconds
            // 
            nudAcquiredSeconds.Dock = DockStyle.Top;
            nudAcquiredSeconds.Location = new Point(10, 18);
            nudAcquiredSeconds.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAcquiredSeconds.Name = "nudAcquiredSeconds";
            nudAcquiredSeconds.Size = new Size(125, 21);
            nudAcquiredSeconds.TabIndex = 1;
            nudAcquiredSeconds.ThousandsSeparator = true;
            // 
            // lblAcquiredSeconds
            // 
            lblAcquiredSeconds.BackColor = Color.White;
            lblAcquiredSeconds.Dock = DockStyle.Top;
            lblAcquiredSeconds.ForeColor = Color.FromArgb(40, 52, 70);
            lblAcquiredSeconds.Location = new Point(10, 0);
            lblAcquiredSeconds.Name = "lblAcquiredSeconds";
            lblAcquiredSeconds.Size = new Size(125, 18);
            lblAcquiredSeconds.TabIndex = 0;
            lblAcquiredSeconds.Text = "ثانیه";
            // 
            // pnlAcquiredCount
            // 
            pnlAcquiredCount.Controls.Add(tableLayoutPanel6);
            pnlAcquiredCount.Dock = DockStyle.Fill;
            pnlAcquiredCount.Location = new Point(0, 0);
            pnlAcquiredCount.Name = "pnlAcquiredCount";
            pnlAcquiredCount.Size = new Size(312, 84);
            pnlAcquiredCount.TabIndex = 6;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Controls.Add(panel23, 0, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(0, 0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel6.Size = new Size(312, 84);
            tableLayoutPanel6.TabIndex = 3;
            // 
            // panel23
            // 
            panel23.Controls.Add(nudAcquiredCount);
            panel23.Controls.Add(lblAcquiredCount);
            panel23.Dock = DockStyle.Fill;
            panel23.Location = new Point(159, 3);
            panel23.Name = "panel23";
            panel23.Padding = new Padding(10, 0, 15, 0);
            panel23.Size = new Size(150, 78);
            panel23.TabIndex = 0;
            // 
            // nudAcquiredCount
            // 
            nudAcquiredCount.Dock = DockStyle.Top;
            nudAcquiredCount.Location = new Point(10, 15);
            nudAcquiredCount.Name = "nudAcquiredCount";
            nudAcquiredCount.Size = new Size(125, 21);
            nudAcquiredCount.TabIndex = 1;
            // 
            // lblAcquiredCount
            // 
            lblAcquiredCount.AutoSize = true;
            lblAcquiredCount.Dock = DockStyle.Top;
            lblAcquiredCount.Location = new Point(10, 0);
            lblAcquiredCount.Name = "lblAcquiredCount";
            lblAcquiredCount.Size = new Size(26, 15);
            lblAcquiredCount.TabIndex = 0;
            lblAcquiredCount.Text = "تعداد";
            // 
            // panel15
            // 
            panel15.Controls.Add(cmbProductionFormat);
            panel15.Controls.Add(lblProductionFormat);
            panel15.Dock = DockStyle.Fill;
            panel15.Location = new Point(639, 92);
            panel15.Name = "panel15";
            panel15.Padding = new Padding(15, 0, 15, 0);
            panel15.Size = new Size(312, 84);
            panel15.TabIndex = 2;
            // 
            // cmbProductionFormat
            // 
            cmbProductionFormat.Dock = DockStyle.Top;
            cmbProductionFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductionFormat.FormattingEnabled = true;
            cmbProductionFormat.Location = new Point(15, 15);
            cmbProductionFormat.Name = "cmbProductionFormat";
            cmbProductionFormat.Size = new Size(282, 23);
            cmbProductionFormat.TabIndex = 4;
            // 
            // lblProductionFormat
            // 
            lblProductionFormat.AutoSize = true;
            lblProductionFormat.Dock = DockStyle.Top;
            lblProductionFormat.Location = new Point(15, 0);
            lblProductionFormat.Name = "lblProductionFormat";
            lblProductionFormat.Size = new Size(40, 15);
            lblProductionFormat.TabIndex = 5;
            lblProductionFormat.Text = "قالب اثر";
            // 
            // panel13
            // 
            panel13.Controls.Add(cmbMainTopic);
            panel13.Controls.Add(lblMainTopic);
            panel13.Dock = DockStyle.Fill;
            panel13.Location = new Point(321, 3);
            panel13.Name = "panel13";
            panel13.Padding = new Padding(15, 0, 15, 0);
            panel13.Size = new Size(312, 83);
            panel13.TabIndex = 1;
            // 
            // cmbMainTopic
            // 
            cmbMainTopic.Dock = DockStyle.Top;
            cmbMainTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMainTopic.FormattingEnabled = true;
            cmbMainTopic.Location = new Point(15, 15);
            cmbMainTopic.Name = "cmbMainTopic";
            cmbMainTopic.Size = new Size(282, 23);
            cmbMainTopic.TabIndex = 1;
            // 
            // lblMainTopic
            // 
            lblMainTopic.AutoSize = true;
            lblMainTopic.Dock = DockStyle.Top;
            lblMainTopic.Location = new Point(15, 0);
            lblMainTopic.Name = "lblMainTopic";
            lblMainTopic.Size = new Size(65, 15);
            lblMainTopic.TabIndex = 3;
            lblMainTopic.Text = "موضوع اصلی";
            // 
            // panel12
            // 
            panel12.Controls.Add(txtAcquiredTitle);
            panel12.Controls.Add(lblAcquiredTitle);
            panel12.Dock = DockStyle.Fill;
            panel12.Location = new Point(639, 3);
            panel12.Name = "panel12";
            panel12.Padding = new Padding(15, 0, 15, 0);
            panel12.Size = new Size(312, 83);
            panel12.TabIndex = 0;
            // 
            // txtAcquiredTitle
            // 
            txtAcquiredTitle.Dock = DockStyle.Top;
            txtAcquiredTitle.Location = new Point(15, 15);
            txtAcquiredTitle.Name = "txtAcquiredTitle";
            txtAcquiredTitle.Size = new Size(282, 21);
            txtAcquiredTitle.TabIndex = 2;
            // 
            // lblAcquiredTitle
            // 
            lblAcquiredTitle.AutoSize = true;
            lblAcquiredTitle.Dock = DockStyle.Top;
            lblAcquiredTitle.Location = new Point(15, 0);
            lblAcquiredTitle.Name = "lblAcquiredTitle";
            lblAcquiredTitle.Size = new Size(46, 15);
            lblAcquiredTitle.TabIndex = 0;
            lblAcquiredTitle.Text = "عنوان اثر";
            // 
            // panel14
            // 
            panel14.Controls.Add(cmbSubTopic);
            panel14.Controls.Add(lblSubTopic);
            panel14.Dock = DockStyle.Fill;
            panel14.Location = new Point(3, 3);
            panel14.Name = "panel14";
            panel14.Padding = new Padding(15, 0, 15, 0);
            panel14.Size = new Size(312, 83);
            panel14.TabIndex = 1;
            // 
            // cmbSubTopic
            // 
            cmbSubTopic.Dock = DockStyle.Top;
            cmbSubTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubTopic.FormattingEnabled = true;
            cmbSubTopic.Location = new Point(15, 15);
            cmbSubTopic.Name = "cmbSubTopic";
            cmbSubTopic.Size = new Size(282, 23);
            cmbSubTopic.TabIndex = 4;
            // 
            // lblSubTopic
            // 
            lblSubTopic.AutoSize = true;
            lblSubTopic.Dock = DockStyle.Top;
            lblSubTopic.Location = new Point(15, 0);
            lblSubTopic.Name = "lblSubTopic";
            lblSubTopic.Size = new Size(65, 15);
            lblSubTopic.TabIndex = 5;
            lblSubTopic.Text = "موضوع فرعی";
            // 
            // publicationInfoPanel
            // 
            publicationInfoPanel.BackColor = Color.White;
            tlpPublicationInfo.SetColumnSpan(publicationInfoPanel, 3);
            publicationInfoPanel.Controls.Add(tableLayoutPanel3);
            publicationInfoPanel.Dock = DockStyle.Fill;
            publicationInfoPanel.Location = new Point(3, 248);
            publicationInfoPanel.Name = "publicationInfoPanel";
            publicationInfoPanel.Size = new Size(954, 179);
            publicationInfoPanel.TabIndex = 4;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(panel21, 1, 1);
            tableLayoutPanel3.Controls.Add(panel20, 0, 1);
            tableLayoutPanel3.Controls.Add(panel19, 1, 0);
            tableLayoutPanel3.Controls.Add(panel18, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 44.5544548F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 55.4455452F));
            tableLayoutPanel3.Size = new Size(954, 179);
            tableLayoutPanel3.TabIndex = 7;
            // 
            // panel21
            // 
            panel21.Controls.Add(txtPublicationDescription);
            panel21.Controls.Add(lblPublicationDescription);
            panel21.Dock = DockStyle.Fill;
            panel21.Location = new Point(3, 82);
            panel21.Name = "panel21";
            panel21.Padding = new Padding(0, 0, 15, 0);
            panel21.Size = new Size(471, 94);
            panel21.TabIndex = 3;
            // 
            // txtPublicationDescription
            // 
            txtPublicationDescription.Dock = DockStyle.Fill;
            txtPublicationDescription.Location = new Point(0, 15);
            txtPublicationDescription.Multiline = true;
            txtPublicationDescription.Name = "txtPublicationDescription";
            txtPublicationDescription.Size = new Size(456, 79);
            txtPublicationDescription.TabIndex = 2;
            // 
            // lblPublicationDescription
            // 
            lblPublicationDescription.AutoSize = true;
            lblPublicationDescription.Dock = DockStyle.Top;
            lblPublicationDescription.Location = new Point(0, 0);
            lblPublicationDescription.Name = "lblPublicationDescription";
            lblPublicationDescription.Size = new Size(55, 15);
            lblPublicationDescription.TabIndex = 5;
            lblPublicationDescription.Text = "شرح انتشار";
            // 
            // panel20
            // 
            panel20.Controls.Add(txtPublicationLink);
            panel20.Controls.Add(lblPublicationLink);
            panel20.Dock = DockStyle.Fill;
            panel20.Location = new Point(480, 82);
            panel20.Name = "panel20";
            panel20.Padding = new Padding(15, 0, 15, 0);
            panel20.Size = new Size(471, 94);
            panel20.TabIndex = 2;
            // 
            // txtPublicationLink
            // 
            txtPublicationLink.Dock = DockStyle.Top;
            txtPublicationLink.Location = new Point(15, 15);
            txtPublicationLink.Name = "txtPublicationLink";
            txtPublicationLink.Size = new Size(441, 21);
            txtPublicationLink.TabIndex = 2;
            txtPublicationLink.TextAlign = HorizontalAlignment.Right;
            // 
            // lblPublicationLink
            // 
            lblPublicationLink.AutoSize = true;
            lblPublicationLink.Dock = DockStyle.Top;
            lblPublicationLink.Location = new Point(15, 0);
            lblPublicationLink.Name = "lblPublicationLink";
            lblPublicationLink.Size = new Size(51, 15);
            lblPublicationLink.TabIndex = 3;
            lblPublicationLink.Text = "لینک انتشار";
            // 
            // panel19
            // 
            panel19.Controls.Add(tableLayoutPanel5);
            panel19.Controls.Add(lblPublicationDate);
            panel19.Dock = DockStyle.Fill;
            panel19.Location = new Point(3, 3);
            panel19.Name = "panel19";
            panel19.Padding = new Padding(0, 0, 15, 0);
            panel19.Size = new Size(471, 73);
            panel19.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(dtpPublicationDate, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Top;
            tableLayoutPanel5.Location = new Point(0, 15);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Size = new Size(456, 50);
            tableLayoutPanel5.TabIndex = 7;
            // 
            // dtpPublicationDate
            // 
            dtpPublicationDate.CalendarFont = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpPublicationDate.Dock = DockStyle.Top;
            dtpPublicationDate.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            dtpPublicationDate.Format = DateTimePickerFormat.Custom;
            dtpPublicationDate.Location = new Point(231, 3);
            dtpPublicationDate.MaxDate = new DateTime(2121, 3, 20, 0, 0, 0, 0);
            dtpPublicationDate.MinDate = new DateTime(1991, 3, 21, 0, 0, 0, 0);
            dtpPublicationDate.Name = "dtpPublicationDate";
            dtpPublicationDate.Size = new Size(222, 21);
            dtpPublicationDate.TabIndex = 6;
            dtpPublicationDate.Value = new DateTime(2026, 11, 21, 0, 0, 0, 0);
            // 
            // lblPublicationDate
            // 
            lblPublicationDate.AutoSize = true;
            lblPublicationDate.Dock = DockStyle.Top;
            lblPublicationDate.Location = new Point(0, 0);
            lblPublicationDate.Name = "lblPublicationDate";
            lblPublicationDate.Size = new Size(57, 15);
            lblPublicationDate.TabIndex = 0;
            lblPublicationDate.Text = "تاریخ انتشار";
            // 
            // panel18
            // 
            panel18.Controls.Add(txtPublicationTitle);
            panel18.Controls.Add(lblPublicationTitle);
            panel18.Dock = DockStyle.Fill;
            panel18.Location = new Point(480, 3);
            panel18.Name = "panel18";
            panel18.Padding = new Padding(15, 0, 15, 0);
            panel18.Size = new Size(471, 73);
            panel18.TabIndex = 0;
            // 
            // txtPublicationTitle
            // 
            txtPublicationTitle.Dock = DockStyle.Top;
            txtPublicationTitle.Location = new Point(15, 15);
            txtPublicationTitle.Name = "txtPublicationTitle";
            txtPublicationTitle.Size = new Size(441, 21);
            txtPublicationTitle.TabIndex = 2;
            // 
            // lblPublicationTitle
            // 
            lblPublicationTitle.AutoSize = true;
            lblPublicationTitle.Dock = DockStyle.Top;
            lblPublicationTitle.Location = new Point(15, 0);
            lblPublicationTitle.Name = "lblPublicationTitle";
            lblPublicationTitle.Size = new Size(59, 15);
            lblPublicationTitle.TabIndex = 0;
            lblPublicationTitle.Text = "عنوان انتشار";
            // 
            // btnCancelPublication
            // 
            btnCancelPublication.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelPublication.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelPublication.Cursor = Cursors.Hand;
            btnCancelPublication.FlatAppearance.BorderSize = 0;
            btnCancelPublication.FlatStyle = FlatStyle.Flat;
            btnCancelPublication.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelPublication.Location = new Point(186, 10);
            btnCancelPublication.Name = "btnCancelPublication";
            btnCancelPublication.Size = new Size(110, 40);
            btnCancelPublication.TabIndex = 3;
            btnCancelPublication.Text = "انصراف";
            btnCancelPublication.UseVisualStyleBackColor = false;
            // 
            // btnSavePublication
            // 
            btnSavePublication.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSavePublication.BackColor = Color.Silver;
            btnSavePublication.Cursor = Cursors.Hand;
            btnSavePublication.FlatAppearance.BorderSize = 0;
            btnSavePublication.FlatStyle = FlatStyle.Flat;
            btnSavePublication.ForeColor = Color.White;
            btnSavePublication.Location = new Point(156, 10);
            btnSavePublication.Name = "btnSavePublication";
            btnSavePublication.Size = new Size(140, 40);
            btnSavePublication.TabIndex = 2;
            btnSavePublication.Text = "ذخیره اطلاعات";
            btnSavePublication.UseVisualStyleBackColor = false;
            // 
            // pnlcontentpublication
            // 
            pnlcontentpublication.BackColor = Color.Gainsboro;
            pnlcontentpublication.Controls.Add(tlpPublicationInfo);
            pnlcontentpublication.Dock = DockStyle.Fill;
            pnlcontentpublication.Location = new Point(0, 65);
            pnlcontentpublication.Name = "pnlcontentpublication";
            pnlcontentpublication.Padding = new Padding(20);
            pnlcontentpublication.Size = new Size(1000, 535);
            pnlcontentpublication.TabIndex = 5;
            // 
            // tlpPublicationInfo
            // 
            tlpPublicationInfo.BackColor = Color.White;
            tlpPublicationInfo.ColumnCount = 3;
            tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpPublicationInfo.Controls.Add(panel5, 2, 3);
            tlpPublicationInfo.Controls.Add(panel4, 1, 3);
            tlpPublicationInfo.Controls.Add(sourceTypePanel, 0, 0);
            tlpPublicationInfo.Controls.Add(publicationInfoPanel, 0, 2);
            tlpPublicationInfo.Controls.Add(pnlVisible, 0, 1);
            tlpPublicationInfo.Controls.Add(panel1, 0, 3);
            tlpPublicationInfo.Dock = DockStyle.Top;
            tlpPublicationInfo.Location = new Point(20, 20);
            tlpPublicationInfo.Name = "tlpPublicationInfo";
            tlpPublicationInfo.RowCount = 4;
            tlpPublicationInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpPublicationInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpPublicationInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpPublicationInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tlpPublicationInfo.Size = new Size(960, 495);
            tlpPublicationInfo.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(btnCancelPublication);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 433);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(0, 0, 15, 0);
            panel5.Size = new Size(314, 59);
            panel5.TabIndex = 10;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(323, 433);
            panel4.Name = "panel4";
            panel4.Size = new Size(314, 59);
            panel4.TabIndex = 9;
            // 
            // pnlVisible
            // 
            tlpPublicationInfo.SetColumnSpan(pnlVisible, 3);
            pnlVisible.Controls.Add(pnlacquiredWorkPanel);
            pnlVisible.Controls.Add(pnlownProductionPanel);
            pnlVisible.Dock = DockStyle.Fill;
            pnlVisible.Location = new Point(3, 63);
            pnlVisible.Name = "pnlVisible";
            pnlVisible.Size = new Size(954, 179);
            pnlVisible.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnSavePublication);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(643, 433);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 0, 15, 0);
            panel1.Size = new Size(314, 59);
            panel1.TabIndex = 6;
            // 
            // PublicationEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(pnlcontentpublication);
            Controls.Add(editHeaderPanel);
            Font = new Font("Microsoft Sans Serif", 9F);
            Name = "PublicationEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1000, 600);
            Resize += PublicationEditPage_Resize;
            editHeaderPanel.ResumeLayout(false);
            editHeaderPanel.PerformLayout();
            sourceTypePanel.ResumeLayout(false);
            sourceTypePanel.PerformLayout();
            pnlownProductionPanel.ResumeLayout(false);
            tlpownProduction.ResumeLayout(false);
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            gBoxproductionInfo.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            pnlacquiredWorkPanel.ResumeLayout(false);
            tlpacquired.ResumeLayout(false);
            panel16.ResumeLayout(false);
            pnlAcquiredDuration.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudAcquiredMinutes).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudAcquiredSeconds).EndInit();
            pnlAcquiredCount.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            panel23.ResumeLayout(false);
            panel23.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAcquiredCount).EndInit();
            panel15.ResumeLayout(false);
            panel15.PerformLayout();
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            panel14.ResumeLayout(false);
            panel14.PerformLayout();
            publicationInfoPanel.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel21.ResumeLayout(false);
            panel21.PerformLayout();
            panel20.ResumeLayout(false);
            panel20.PerformLayout();
            panel19.ResumeLayout(false);
            panel19.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            panel18.ResumeLayout(false);
            panel18.PerformLayout();
            pnlcontentpublication.ResumeLayout(false);
            tlpPublicationInfo.ResumeLayout(false);
            panel5.ResumeLayout(false);
            pnlVisible.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel editHeaderPanel;
        private Label lblEditTitle;
        private Panel sourceTypePanel;
        private Label lblSourceType;
        private RadioButton rdoOwnProduction;
        private RadioButton rdoAcquired;
        private Panel pnlownProductionPanel;
        private TextBox txtOwnTitle;
        private ComboBox cmbProduction;
        private Label lblProduction;
        private TextBox txtOwnFormat;
        private TextBox txtOwnSubTopic;
        private TextBox txtOwnMainTopic;
        private Panel pnlacquiredWorkPanel;
        private Label lblMainTopic;
        private TextBox txtAcquiredTitle;
        private ComboBox cmbMainTopic;
        private Label lblAcquiredTitle;
        private Label lblSubTopic;
        private ComboBox cmbSubTopic;
        private Label lblProductionFormat;
        private ComboBox cmbProductionFormat;
        private Panel publicationInfoPanel;
        private Label lblPublicationDescription;
        private Label lblPublicationLink;
        private TextBox txtPublicationLink;
        private Label lblPublicationDate;
        private DateTimePicker dtpPublicationDate;
        private TextBox txtPublicationDescription;
        private Button btnCancelPublication;
        private Button btnSavePublication;
        private TextBox txtPublicationTitle;
        private Label lblPublicationTitle;
        private Panel pnlcontentpublication;
        private TableLayoutPanel tlpPublicationInfo;
        private Panel pnlVisible;
        private Panel panel5;
        private Panel panel4;
        private Panel panel1;
        private GroupBox gBoxproductionInfo;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel9;
        private Panel panel8;
        private Panel panel7;
        private Panel panel6;
        private Panel panel10;
        private Panel panel11;
        private Label lblOwnQuantity;
        private TextBox txtOwnQuantity;
        private Panel pnlAcquiredDuration;
        private NumericUpDown nudAcquiredSeconds;
        private NumericUpDown nudAcquiredMinutes;
        private Label lblAcquiredSeconds;
        private Label lblAcquiredMinutes;
        private Panel pnlAcquiredCount;
        private NumericUpDown nudAcquiredCount;
        private Label lblAcquiredCount;
        private TableLayoutPanel tlpacquired;
        private Panel panel17;
        private Panel panel16;
        private Panel panel15;
        private Panel panel13;
        private Panel panel12;
        private Panel panel14;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel21;
        private Panel panel20;
        private Panel panel19;
        private Panel panel18;
        private TableLayoutPanel tableLayoutPanel4;
        private Panel panel3;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private Panel panel23;
        private TableLayoutPanel tlpownProduction;
        private Label lblOwnFormat;
        private Label lblOwnSubTopic;
        private Label lblOwnMainTopic;
        private Label lblOwnTitle;
    }
}
