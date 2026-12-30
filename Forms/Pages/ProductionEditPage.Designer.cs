
namespace Chanel_Reports.Forms.Pages
{
    partial class ProductionEditPage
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
            components = new System.ComponentModel.Container();
            editHeaderPanel = new Panel();
            lblProductionCode = new Label();
            lblEditTitle = new Label();
            rdoIndependentContent = new RadioButton();
            rdoBasedOnContent = new RadioButton();
            lblContentInfo = new Label();
            lblContent = new Label();
            cmbContent = new ComboBox();
            productionPanel = new Panel();
            productionInfoPanel = new TableLayoutPanel();
            tlpProductionEnd = new TableLayoutPanel();
            pnlProductionLogoFile = new Panel();
            chkHasNoLogoFile = new CheckBox();
            chkHasLogoFile = new CheckBox();
            lblLogoFile = new Label();
            pnlQuantity = new Panel();
            pnlDuration = new Panel();
            tplDuration = new TableLayoutPanel();
            panel1 = new Panel();
            nudMinutes = new NumericUpDown();
            lblMinutes = new Label();
            panel2 = new Panel();
            nudSeconds = new NumericUpDown();
            lblSeconds = new Label();
            pnlCount = new Panel();
            tplCount = new TableLayoutPanel();
            panel3 = new Panel();
            nudCount = new NumericUpDown();
            lblCount = new Label();
            pnlProductionDate = new Panel();
            dtpProductionDate = new DateTimePicker();
            lblProductionDate = new Label();
            pnlBasedOn = new Panel();
            label1 = new Label();
            gbxProductionInfo = new GroupBox();
            tlpProductionInfo = new TableLayoutPanel();
            pnlProductionTitle = new Panel();
            txtProductionTitle = new TextBox();
            lblProductionTitle = new Label();
            pnlProducer = new Panel();
            cmbProducer = new ComboBox();
            lblProducer = new Label();
            pnlDescription = new Panel();
            txtDescription = new TextBox();
            lblDescription = new Label();
            pnlDeliveryDate = new Panel();
            dtpDeliveryDate = new DateTimePicker();
            lblDeliveryDate = new Label();
            pnlProductionFormat = new Panel();
            cmbProductionFormat = new ComboBox();
            lblProductionFormat = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            pnlProductionBranch = new Panel();
            cmbBranch = new ComboBox();
            lblBranch = new Label();
            pnlTopicSelection = new Panel();
            cmbSubTopic = new ComboBox();
            lblSubTopic = new Label();
            pnlMainTopic = new Panel();
            cmbMainTopic = new ComboBox();
            lblMainTopic = new Label();
            pnlEditTopic = new Panel();
            chkTopic = new CheckBox();
            tlpDiscPath = new TableLayoutPanel();
            pnlNotes = new Panel();
            txtNotes = new TextBox();
            lblNotes = new Label();
            pnlStoragePath = new Panel();
            pnlpath = new Panel();
            txtStoragePath = new TextBox();
            btnBrowseStorage = new Button();
            lblStoragePath = new Label();
            pnlBtnSave = new Panel();
            btnSaveBackProduction = new Button();
            btnSaveProduction = new Button();
            pnlBtnCancel = new Panel();
            btnCancelProduction = new Button();
            pnlTOP = new Panel();
            tlpCollection = new TableLayoutPanel();
            cmbCollection = new ComboBox();
            lblCollection = new Label();
            btnNewCollection = new Button();
            pnlSelectContent = new Panel();
            toolTip1 = new ToolTip(components);
            editHeaderPanel.SuspendLayout();
            productionPanel.SuspendLayout();
            productionInfoPanel.SuspendLayout();
            tlpProductionEnd.SuspendLayout();
            pnlProductionLogoFile.SuspendLayout();
            pnlQuantity.SuspendLayout();
            pnlDuration.SuspendLayout();
            tplDuration.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutes).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSeconds).BeginInit();
            pnlCount.SuspendLayout();
            tplCount.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCount).BeginInit();
            pnlProductionDate.SuspendLayout();
            pnlBasedOn.SuspendLayout();
            gbxProductionInfo.SuspendLayout();
            tlpProductionInfo.SuspendLayout();
            pnlProductionTitle.SuspendLayout();
            pnlProducer.SuspendLayout();
            pnlDescription.SuspendLayout();
            pnlDeliveryDate.SuspendLayout();
            pnlProductionFormat.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            pnlProductionBranch.SuspendLayout();
            pnlTopicSelection.SuspendLayout();
            pnlMainTopic.SuspendLayout();
            pnlEditTopic.SuspendLayout();
            tlpDiscPath.SuspendLayout();
            pnlNotes.SuspendLayout();
            pnlStoragePath.SuspendLayout();
            pnlpath.SuspendLayout();
            pnlBtnSave.SuspendLayout();
            pnlBtnCancel.SuspendLayout();
            pnlTOP.SuspendLayout();
            tlpCollection.SuspendLayout();
            pnlSelectContent.SuspendLayout();
            SuspendLayout();
            // 
            // editHeaderPanel
            // 
            editHeaderPanel.BackColor = Color.White;
            editHeaderPanel.Controls.Add(lblProductionCode);
            editHeaderPanel.Controls.Add(lblEditTitle);
            editHeaderPanel.Dock = DockStyle.Top;
            editHeaderPanel.Location = new Point(0, 0);
            editHeaderPanel.Name = "editHeaderPanel";
            editHeaderPanel.Padding = new Padding(0, 0, 30, 0);
            editHeaderPanel.Size = new Size(946, 65);
            editHeaderPanel.TabIndex = 0;
            // 
            // lblProductionCode
            // 
            lblProductionCode.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblProductionCode.Font = new Font("B Yekan", 9F);
            lblProductionCode.Location = new Point(643, 47);
            lblProductionCode.Name = "lblProductionCode";
            lblProductionCode.Size = new Size(270, 18);
            lblProductionCode.TabIndex = 0;
            lblProductionCode.Text = "ثبت محتوای جدید";
            lblProductionCode.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEditTitle
            // 
            lblEditTitle.BackColor = Color.White;
            lblEditTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblEditTitle.Location = new Point(799, 9);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(102, 38);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "ثبت تولید جدید";
            // 
            // rdoIndependentContent
            // 
            rdoIndependentContent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoIndependentContent.AutoSize = true;
            rdoIndependentContent.Location = new Point(75, 33);
            rdoIndependentContent.Name = "rdoIndependentContent";
            rdoIndependentContent.Size = new Size(101, 20);
            rdoIndependentContent.TabIndex = 2;
            rdoIndependentContent.Text = "مستقل از محتوا";
            rdoIndependentContent.UseVisualStyleBackColor = true;
            // 
            // rdoBasedOnContent
            // 
            rdoBasedOnContent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rdoBasedOnContent.AutoSize = true;
            rdoBasedOnContent.Location = new Point(80, 6);
            rdoBasedOnContent.Name = "rdoBasedOnContent";
            rdoBasedOnContent.Size = new Size(96, 20);
            rdoBasedOnContent.TabIndex = 1;
            rdoBasedOnContent.Text = "مبتنی بر محتوا";
            rdoBasedOnContent.UseVisualStyleBackColor = true;
            // 
            // lblContentInfo
            // 
            lblContentInfo.AutoSize = true;
            lblContentInfo.Dock = DockStyle.Fill;
            lblContentInfo.Location = new Point(3, 0);
            lblContentInfo.Name = "lblContentInfo";
            lblContentInfo.Padding = new Padding(15, 2, 15, 2);
            lblContentInfo.Size = new Size(297, 65);
            lblContentInfo.TabIndex = 0;
            lblContentInfo.Text = "جزئیات محتوا";
            lblContentInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblContent
            // 
            lblContent.BackColor = Color.White;
            lblContent.Dock = DockStyle.Top;
            lblContent.ForeColor = Color.FromArgb(40, 52, 70);
            lblContent.Location = new Point(15, 0);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(266, 18);
            lblContent.TabIndex = 0;
            lblContent.Text = "محتوای مرتبط";
            // 
            // cmbContent
            // 
            cmbContent.Dock = DockStyle.Top;
            cmbContent.FormattingEnabled = true;
            cmbContent.Location = new Point(15, 18);
            cmbContent.Name = "cmbContent";
            cmbContent.Size = new Size(266, 24);
            cmbContent.TabIndex = 3;
            // 
            // productionPanel
            // 
            productionPanel.BackColor = Color.LightGray;
            productionPanel.Controls.Add(productionInfoPanel);
            productionPanel.Dock = DockStyle.Fill;
            productionPanel.Location = new Point(0, 65);
            productionPanel.Name = "productionPanel";
            productionPanel.Padding = new Padding(20);
            productionPanel.Size = new Size(946, 563);
            productionPanel.TabIndex = 1;
            // 
            // productionInfoPanel
            // 
            productionInfoPanel.BackColor = Color.White;
            productionInfoPanel.ColumnCount = 3;
            productionInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            productionInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            productionInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            productionInfoPanel.Controls.Add(tlpProductionEnd, 0, 4);
            productionInfoPanel.Controls.Add(lblContentInfo, 2, 0);
            productionInfoPanel.Controls.Add(pnlBasedOn, 0, 0);
            productionInfoPanel.Controls.Add(gbxProductionInfo, 0, 1);
            productionInfoPanel.Controls.Add(tlpDiscPath, 0, 5);
            productionInfoPanel.Controls.Add(pnlBtnSave, 0, 6);
            productionInfoPanel.Controls.Add(pnlBtnCancel, 2, 6);
            productionInfoPanel.Controls.Add(pnlTOP, 1, 0);
            productionInfoPanel.Dock = DockStyle.Fill;
            productionInfoPanel.Location = new Point(20, 20);
            productionInfoPanel.Name = "productionInfoPanel";
            productionInfoPanel.RowCount = 7;
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 18.77907F));
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 18.77907F));
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 21.7441864F));
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 21.317831F));
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 19.3798447F));
            productionInfoPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            productionInfoPanel.Size = new Size(906, 523);
            productionInfoPanel.TabIndex = 1;
            // 
            // tlpProductionEnd
            // 
            tlpProductionEnd.ColumnCount = 3;
            productionInfoPanel.SetColumnSpan(tlpProductionEnd, 3);
            tlpProductionEnd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpProductionEnd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpProductionEnd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpProductionEnd.Controls.Add(pnlProductionLogoFile, 2, 0);
            tlpProductionEnd.Controls.Add(pnlQuantity, 1, 0);
            tlpProductionEnd.Controls.Add(pnlProductionDate, 0, 0);
            tlpProductionEnd.Dock = DockStyle.Fill;
            tlpProductionEnd.Location = new Point(0, 296);
            tlpProductionEnd.Margin = new Padding(0);
            tlpProductionEnd.Name = "tlpProductionEnd";
            tlpProductionEnd.RowCount = 1;
            tlpProductionEnd.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProductionEnd.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpProductionEnd.Size = new Size(906, 83);
            tlpProductionEnd.TabIndex = 0;
            // 
            // pnlProductionLogoFile
            // 
            pnlProductionLogoFile.Controls.Add(chkHasNoLogoFile);
            pnlProductionLogoFile.Controls.Add(chkHasLogoFile);
            pnlProductionLogoFile.Controls.Add(lblLogoFile);
            pnlProductionLogoFile.Dock = DockStyle.Fill;
            pnlProductionLogoFile.Location = new Point(3, 3);
            pnlProductionLogoFile.Name = "pnlProductionLogoFile";
            pnlProductionLogoFile.Padding = new Padding(15, 0, 15, 0);
            pnlProductionLogoFile.Size = new Size(297, 77);
            pnlProductionLogoFile.TabIndex = 0;
            // 
            // chkHasNoLogoFile
            // 
            chkHasNoLogoFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkHasNoLogoFile.AutoSize = true;
            chkHasNoLogoFile.Location = new Point(68, 22);
            chkHasNoLogoFile.Name = "chkHasNoLogoFile";
            chkHasNoLogoFile.Size = new Size(95, 20);
            chkHasNoLogoFile.TabIndex = 17;
            chkHasNoLogoFile.Text = "فایل بدون لوگو";
            chkHasNoLogoFile.UseVisualStyleBackColor = true;
            // 
            // chkHasLogoFile
            // 
            chkHasLogoFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkHasLogoFile.AutoSize = true;
            chkHasLogoFile.Location = new Point(167, 23);
            chkHasLogoFile.Name = "chkHasLogoFile";
            chkHasLogoFile.Size = new Size(78, 20);
            chkHasLogoFile.TabIndex = 16;
            chkHasLogoFile.Text = "فایل با لوگو";
            chkHasLogoFile.UseVisualStyleBackColor = true;
            // 
            // lblLogoFile
            // 
            lblLogoFile.BackColor = Color.White;
            lblLogoFile.Dock = DockStyle.Top;
            lblLogoFile.ForeColor = Color.FromArgb(40, 52, 70);
            lblLogoFile.Location = new Point(15, 0);
            lblLogoFile.Name = "lblLogoFile";
            lblLogoFile.Size = new Size(267, 18);
            lblLogoFile.TabIndex = 0;
            lblLogoFile.Text = "لوگو فایل";
            // 
            // pnlQuantity
            // 
            pnlQuantity.Controls.Add(pnlDuration);
            pnlQuantity.Controls.Add(pnlCount);
            pnlQuantity.Dock = DockStyle.Fill;
            pnlQuantity.Location = new Point(306, 3);
            pnlQuantity.Name = "pnlQuantity";
            pnlQuantity.Padding = new Padding(15, 0, 15, 0);
            pnlQuantity.Size = new Size(296, 77);
            pnlQuantity.TabIndex = 6;
            // 
            // pnlDuration
            // 
            pnlDuration.Controls.Add(tplDuration);
            pnlDuration.Dock = DockStyle.Fill;
            pnlDuration.Location = new Point(15, 0);
            pnlDuration.Name = "pnlDuration";
            pnlDuration.Size = new Size(266, 77);
            pnlDuration.TabIndex = 0;
            // 
            // tplDuration
            // 
            tplDuration.ColumnCount = 2;
            tplDuration.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tplDuration.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tplDuration.Controls.Add(panel1, 1, 0);
            tplDuration.Controls.Add(panel2, 0, 0);
            tplDuration.Dock = DockStyle.Fill;
            tplDuration.Location = new Point(0, 0);
            tplDuration.Name = "tplDuration";
            tplDuration.RowCount = 1;
            tplDuration.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplDuration.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tplDuration.Size = new Size(266, 77);
            tplDuration.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(nudMinutes);
            panel1.Controls.Add(lblMinutes);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(127, 71);
            panel1.TabIndex = 0;
            // 
            // nudMinutes
            // 
            nudMinutes.Dock = DockStyle.Top;
            nudMinutes.Location = new Point(0, 18);
            nudMinutes.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMinutes.Name = "nudMinutes";
            nudMinutes.Size = new Size(127, 24);
            nudMinutes.TabIndex = 14;
            nudMinutes.ThousandsSeparator = true;
            // 
            // lblMinutes
            // 
            lblMinutes.BackColor = Color.White;
            lblMinutes.Dock = DockStyle.Top;
            lblMinutes.ForeColor = Color.FromArgb(40, 52, 70);
            lblMinutes.Location = new Point(0, 0);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(127, 18);
            lblMinutes.TabIndex = 0;
            lblMinutes.Text = "دقیقه";
            // 
            // panel2
            // 
            panel2.Controls.Add(nudSeconds);
            panel2.Controls.Add(lblSeconds);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(136, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(127, 71);
            panel2.TabIndex = 0;
            // 
            // nudSeconds
            // 
            nudSeconds.Dock = DockStyle.Top;
            nudSeconds.Location = new Point(0, 18);
            nudSeconds.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudSeconds.Name = "nudSeconds";
            nudSeconds.Size = new Size(127, 24);
            nudSeconds.TabIndex = 15;
            nudSeconds.ThousandsSeparator = true;
            // 
            // lblSeconds
            // 
            lblSeconds.BackColor = Color.White;
            lblSeconds.Dock = DockStyle.Top;
            lblSeconds.ForeColor = Color.FromArgb(40, 52, 70);
            lblSeconds.Location = new Point(0, 0);
            lblSeconds.Name = "lblSeconds";
            lblSeconds.Size = new Size(127, 18);
            lblSeconds.TabIndex = 0;
            lblSeconds.Text = "ثانیه";
            // 
            // pnlCount
            // 
            pnlCount.Controls.Add(tplCount);
            pnlCount.Dock = DockStyle.Fill;
            pnlCount.Location = new Point(15, 0);
            pnlCount.Name = "pnlCount";
            pnlCount.Size = new Size(266, 77);
            pnlCount.TabIndex = 0;
            // 
            // tplCount
            // 
            tplCount.ColumnCount = 2;
            tplCount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tplCount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tplCount.Controls.Add(panel3, 0, 0);
            tplCount.Dock = DockStyle.Fill;
            tplCount.Location = new Point(0, 0);
            tplCount.Name = "tplCount";
            tplCount.RowCount = 1;
            tplCount.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tplCount.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tplCount.Size = new Size(266, 77);
            tplCount.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(nudCount);
            panel3.Controls.Add(lblCount);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(136, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(127, 71);
            panel3.TabIndex = 0;
            // 
            // nudCount
            // 
            nudCount.Dock = DockStyle.Top;
            nudCount.Location = new Point(0, 16);
            nudCount.Name = "nudCount";
            nudCount.Size = new Size(127, 24);
            nudCount.TabIndex = 15;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Dock = DockStyle.Top;
            lblCount.Location = new Point(0, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(34, 16);
            lblCount.TabIndex = 0;
            lblCount.Text = "تعداد";
            // 
            // pnlProductionDate
            // 
            pnlProductionDate.Controls.Add(dtpProductionDate);
            pnlProductionDate.Controls.Add(lblProductionDate);
            pnlProductionDate.Dock = DockStyle.Fill;
            pnlProductionDate.Location = new Point(608, 3);
            pnlProductionDate.Name = "pnlProductionDate";
            pnlProductionDate.Padding = new Padding(15, 0, 15, 0);
            pnlProductionDate.Size = new Size(295, 77);
            pnlProductionDate.TabIndex = 0;
            // 
            // dtpProductionDate
            // 
            dtpProductionDate.CustomFormat = "yyyy/MM/dd";
            dtpProductionDate.Dock = DockStyle.Top;
            dtpProductionDate.Format = DateTimePickerFormat.Custom;
            dtpProductionDate.Location = new Point(15, 18);
            dtpProductionDate.Name = "dtpProductionDate";
            dtpProductionDate.RightToLeftLayout = true;
            dtpProductionDate.Size = new Size(265, 24);
            dtpProductionDate.TabIndex = 13;
            // 
            // lblProductionDate
            // 
            lblProductionDate.BackColor = Color.White;
            lblProductionDate.Dock = DockStyle.Top;
            lblProductionDate.ForeColor = Color.FromArgb(40, 52, 70);
            lblProductionDate.Location = new Point(15, 0);
            lblProductionDate.Name = "lblProductionDate";
            lblProductionDate.Size = new Size(265, 18);
            lblProductionDate.TabIndex = 0;
            lblProductionDate.Text = "تاریخ تولید";
            // 
            // pnlBasedOn
            // 
            pnlBasedOn.Controls.Add(label1);
            pnlBasedOn.Controls.Add(rdoIndependentContent);
            pnlBasedOn.Controls.Add(rdoBasedOnContent);
            pnlBasedOn.Dock = DockStyle.Fill;
            pnlBasedOn.Location = new Point(608, 3);
            pnlBasedOn.Name = "pnlBasedOn";
            pnlBasedOn.Padding = new Padding(15, 0, 15, 0);
            pnlBasedOn.Size = new Size(295, 59);
            pnlBasedOn.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(192, 20);
            label1.Name = "label1";
            label1.Size = new Size(51, 16);
            label1.TabIndex = 0;
            label1.Text = "نوع تولید";
            // 
            // gbxProductionInfo
            // 
            productionInfoPanel.SetColumnSpan(gbxProductionInfo, 3);
            gbxProductionInfo.Controls.Add(tlpProductionInfo);
            gbxProductionInfo.Dock = DockStyle.Fill;
            gbxProductionInfo.Location = new Point(3, 68);
            gbxProductionInfo.Name = "gbxProductionInfo";
            productionInfoPanel.SetRowSpan(gbxProductionInfo, 3);
            gbxProductionInfo.Size = new Size(900, 225);
            gbxProductionInfo.TabIndex = 3;
            gbxProductionInfo.TabStop = false;
            gbxProductionInfo.Text = "اطلاعات کلی تولید";
            // 
            // tlpProductionInfo
            // 
            tlpProductionInfo.ColumnCount = 3;
            tlpProductionInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpProductionInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpProductionInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpProductionInfo.Controls.Add(pnlProductionTitle, 0, 0);
            tlpProductionInfo.Controls.Add(pnlProducer, 1, 0);
            tlpProductionInfo.Controls.Add(pnlDescription, 0, 1);
            tlpProductionInfo.Controls.Add(pnlDeliveryDate, 2, 0);
            tlpProductionInfo.Controls.Add(pnlProductionFormat, 2, 1);
            tlpProductionInfo.Controls.Add(tableLayoutPanel4, 0, 2);
            tlpProductionInfo.Dock = DockStyle.Fill;
            tlpProductionInfo.Location = new Point(3, 20);
            tlpProductionInfo.Name = "tlpProductionInfo";
            tlpProductionInfo.RowCount = 3;
            tlpProductionInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpProductionInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpProductionInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpProductionInfo.Size = new Size(894, 202);
            tlpProductionInfo.TabIndex = 0;
            // 
            // pnlProductionTitle
            // 
            pnlProductionTitle.Controls.Add(txtProductionTitle);
            pnlProductionTitle.Controls.Add(lblProductionTitle);
            pnlProductionTitle.Dock = DockStyle.Fill;
            pnlProductionTitle.Location = new Point(600, 3);
            pnlProductionTitle.Name = "pnlProductionTitle";
            pnlProductionTitle.Padding = new Padding(15, 0, 15, 0);
            pnlProductionTitle.Size = new Size(291, 61);
            pnlProductionTitle.TabIndex = 0;
            // 
            // txtProductionTitle
            // 
            txtProductionTitle.Dock = DockStyle.Top;
            txtProductionTitle.Location = new Point(15, 18);
            txtProductionTitle.Name = "txtProductionTitle";
            txtProductionTitle.Size = new Size(261, 24);
            txtProductionTitle.TabIndex = 4;
            // 
            // lblProductionTitle
            // 
            lblProductionTitle.BackColor = Color.White;
            lblProductionTitle.Dock = DockStyle.Top;
            lblProductionTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblProductionTitle.Location = new Point(15, 0);
            lblProductionTitle.Name = "lblProductionTitle";
            lblProductionTitle.Size = new Size(261, 18);
            lblProductionTitle.TabIndex = 0;
            lblProductionTitle.Text = "عنوان تولید";
            // 
            // pnlProducer
            // 
            pnlProducer.Controls.Add(cmbProducer);
            pnlProducer.Controls.Add(lblProducer);
            pnlProducer.Dock = DockStyle.Fill;
            pnlProducer.Location = new Point(303, 3);
            pnlProducer.Name = "pnlProducer";
            pnlProducer.Padding = new Padding(15, 0, 15, 0);
            pnlProducer.Size = new Size(291, 61);
            pnlProducer.TabIndex = 0;
            // 
            // cmbProducer
            // 
            cmbProducer.Dock = DockStyle.Top;
            cmbProducer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducer.FormattingEnabled = true;
            cmbProducer.Location = new Point(15, 18);
            cmbProducer.Name = "cmbProducer";
            cmbProducer.Size = new Size(261, 24);
            cmbProducer.TabIndex = 5;
            // 
            // lblProducer
            // 
            lblProducer.BackColor = Color.White;
            lblProducer.Dock = DockStyle.Top;
            lblProducer.ForeColor = Color.FromArgb(40, 52, 70);
            lblProducer.Location = new Point(15, 0);
            lblProducer.Name = "lblProducer";
            lblProducer.Size = new Size(261, 18);
            lblProducer.TabIndex = 0;
            lblProducer.Text = "تولیدکننده";
            // 
            // pnlDescription
            // 
            tlpProductionInfo.SetColumnSpan(pnlDescription, 2);
            pnlDescription.Controls.Add(txtDescription);
            pnlDescription.Controls.Add(lblDescription);
            pnlDescription.Dock = DockStyle.Fill;
            pnlDescription.Location = new Point(303, 70);
            pnlDescription.Name = "pnlDescription";
            pnlDescription.Padding = new Padding(15, 0, 15, 0);
            pnlDescription.Size = new Size(588, 61);
            pnlDescription.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Location = new Point(15, 18);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(558, 43);
            txtDescription.TabIndex = 7;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.White;
            lblDescription.Dock = DockStyle.Top;
            lblDescription.ForeColor = Color.FromArgb(40, 52, 70);
            lblDescription.Location = new Point(15, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(558, 18);
            lblDescription.TabIndex = 0;
            lblDescription.Text = "شرح تولید";
            // 
            // pnlDeliveryDate
            // 
            pnlDeliveryDate.Controls.Add(dtpDeliveryDate);
            pnlDeliveryDate.Controls.Add(lblDeliveryDate);
            pnlDeliveryDate.Dock = DockStyle.Fill;
            pnlDeliveryDate.Location = new Point(3, 3);
            pnlDeliveryDate.Name = "pnlDeliveryDate";
            pnlDeliveryDate.Padding = new Padding(15, 0, 15, 0);
            pnlDeliveryDate.Size = new Size(294, 61);
            pnlDeliveryDate.TabIndex = 0;
            // 
            // dtpDeliveryDate
            // 
            dtpDeliveryDate.CalendarFont = new Font("Microsoft Sans Serif", 8F);
            dtpDeliveryDate.CustomFormat = "dd/MM/yyyy";
            dtpDeliveryDate.Dock = DockStyle.Top;
            dtpDeliveryDate.Format = DateTimePickerFormat.Custom;
            dtpDeliveryDate.Location = new Point(15, 18);
            dtpDeliveryDate.Name = "dtpDeliveryDate";
            dtpDeliveryDate.RightToLeft = RightToLeft.No;
            dtpDeliveryDate.RightToLeftLayout = true;
            dtpDeliveryDate.Size = new Size(264, 24);
            dtpDeliveryDate.TabIndex = 6;
            // 
            // lblDeliveryDate
            // 
            lblDeliveryDate.BackColor = Color.White;
            lblDeliveryDate.Dock = DockStyle.Top;
            lblDeliveryDate.ForeColor = Color.FromArgb(40, 52, 70);
            lblDeliveryDate.Location = new Point(15, 0);
            lblDeliveryDate.Name = "lblDeliveryDate";
            lblDeliveryDate.Size = new Size(264, 18);
            lblDeliveryDate.TabIndex = 0;
            lblDeliveryDate.Text = "تاریخ تحویل به تولیدکننده";
            // 
            // pnlProductionFormat
            // 
            pnlProductionFormat.Controls.Add(cmbProductionFormat);
            pnlProductionFormat.Controls.Add(lblProductionFormat);
            pnlProductionFormat.Dock = DockStyle.Fill;
            pnlProductionFormat.Location = new Point(3, 70);
            pnlProductionFormat.Name = "pnlProductionFormat";
            pnlProductionFormat.Padding = new Padding(15, 0, 15, 0);
            pnlProductionFormat.Size = new Size(294, 61);
            pnlProductionFormat.TabIndex = 0;
            // 
            // cmbProductionFormat
            // 
            cmbProductionFormat.Dock = DockStyle.Top;
            cmbProductionFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductionFormat.FormattingEnabled = true;
            cmbProductionFormat.Location = new Point(15, 18);
            cmbProductionFormat.Name = "cmbProductionFormat";
            cmbProductionFormat.Size = new Size(264, 24);
            cmbProductionFormat.TabIndex = 8;
            // 
            // lblProductionFormat
            // 
            lblProductionFormat.BackColor = Color.White;
            lblProductionFormat.Dock = DockStyle.Top;
            lblProductionFormat.ForeColor = Color.FromArgb(40, 52, 70);
            lblProductionFormat.Location = new Point(15, 0);
            lblProductionFormat.Name = "lblProductionFormat";
            lblProductionFormat.Size = new Size(264, 18);
            lblProductionFormat.TabIndex = 0;
            lblProductionFormat.Text = "قالب تولید";
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 4;
            tlpProductionInfo.SetColumnSpan(tableLayoutPanel4, 3);
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel4.Controls.Add(pnlProductionBranch, 0, 0);
            tableLayoutPanel4.Controls.Add(pnlTopicSelection, 3, 0);
            tableLayoutPanel4.Controls.Add(pnlMainTopic, 2, 0);
            tableLayoutPanel4.Controls.Add(pnlEditTopic, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(0, 134);
            tableLayoutPanel4.Margin = new Padding(0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(894, 68);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // pnlProductionBranch
            // 
            pnlProductionBranch.Controls.Add(cmbBranch);
            pnlProductionBranch.Controls.Add(lblBranch);
            pnlProductionBranch.Dock = DockStyle.Fill;
            pnlProductionBranch.Location = new Point(645, 0);
            pnlProductionBranch.Margin = new Padding(3, 0, 3, 0);
            pnlProductionBranch.Name = "pnlProductionBranch";
            pnlProductionBranch.Padding = new Padding(30, 0, 15, 0);
            pnlProductionBranch.Size = new Size(246, 68);
            pnlProductionBranch.TabIndex = 0;
            // 
            // cmbBranch
            // 
            cmbBranch.Dock = DockStyle.Top;
            cmbBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBranch.FormattingEnabled = true;
            cmbBranch.Location = new Point(30, 18);
            cmbBranch.Name = "cmbBranch";
            cmbBranch.Size = new Size(201, 24);
            cmbBranch.TabIndex = 9;
            // 
            // lblBranch
            // 
            lblBranch.BackColor = Color.White;
            lblBranch.Dock = DockStyle.Top;
            lblBranch.ForeColor = Color.FromArgb(40, 52, 70);
            lblBranch.Location = new Point(30, 0);
            lblBranch.Name = "lblBranch";
            lblBranch.Size = new Size(201, 18);
            lblBranch.TabIndex = 0;
            lblBranch.Text = "مرکز تولید";
            // 
            // pnlTopicSelection
            // 
            pnlTopicSelection.Controls.Add(cmbSubTopic);
            pnlTopicSelection.Controls.Add(lblSubTopic);
            pnlTopicSelection.Dock = DockStyle.Fill;
            pnlTopicSelection.Location = new Point(3, 3);
            pnlTopicSelection.Name = "pnlTopicSelection";
            pnlTopicSelection.Padding = new Padding(15, 0, 15, 0);
            pnlTopicSelection.Size = new Size(248, 62);
            pnlTopicSelection.TabIndex = 0;
            // 
            // cmbSubTopic
            // 
            cmbSubTopic.Dock = DockStyle.Top;
            cmbSubTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubTopic.FormattingEnabled = true;
            cmbSubTopic.Location = new Point(15, 18);
            cmbSubTopic.Name = "cmbSubTopic";
            cmbSubTopic.Size = new Size(218, 24);
            cmbSubTopic.TabIndex = 12;
            // 
            // lblSubTopic
            // 
            lblSubTopic.BackColor = Color.White;
            lblSubTopic.Dock = DockStyle.Top;
            lblSubTopic.ForeColor = Color.FromArgb(40, 52, 70);
            lblSubTopic.Location = new Point(15, 0);
            lblSubTopic.Name = "lblSubTopic";
            lblSubTopic.Size = new Size(218, 18);
            lblSubTopic.TabIndex = 0;
            lblSubTopic.Text = "موضوع فرعی";
            // 
            // pnlMainTopic
            // 
            pnlMainTopic.Controls.Add(cmbMainTopic);
            pnlMainTopic.Controls.Add(lblMainTopic);
            pnlMainTopic.Dock = DockStyle.Fill;
            pnlMainTopic.Location = new Point(257, 3);
            pnlMainTopic.Name = "pnlMainTopic";
            pnlMainTopic.Padding = new Padding(15, 0, 15, 0);
            pnlMainTopic.Size = new Size(247, 62);
            pnlMainTopic.TabIndex = 0;
            // 
            // cmbMainTopic
            // 
            cmbMainTopic.Dock = DockStyle.Top;
            cmbMainTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMainTopic.FormattingEnabled = true;
            cmbMainTopic.Location = new Point(15, 18);
            cmbMainTopic.Name = "cmbMainTopic";
            cmbMainTopic.Size = new Size(217, 24);
            cmbMainTopic.TabIndex = 11;
            // 
            // lblMainTopic
            // 
            lblMainTopic.BackColor = Color.White;
            lblMainTopic.Dock = DockStyle.Top;
            lblMainTopic.ForeColor = Color.FromArgb(40, 52, 70);
            lblMainTopic.Location = new Point(15, 0);
            lblMainTopic.Name = "lblMainTopic";
            lblMainTopic.Size = new Size(217, 18);
            lblMainTopic.TabIndex = 0;
            lblMainTopic.Text = "موضوع اصلی";
            // 
            // pnlEditTopic
            // 
            pnlEditTopic.Controls.Add(chkTopic);
            pnlEditTopic.Dock = DockStyle.Fill;
            pnlEditTopic.Location = new Point(510, 3);
            pnlEditTopic.Name = "pnlEditTopic";
            pnlEditTopic.Size = new Size(129, 62);
            pnlEditTopic.TabIndex = 0;
            // 
            // chkTopic
            // 
            chkTopic.Anchor = AnchorStyles.Top;
            chkTopic.AutoSize = true;
            chkTopic.Location = new Point(3, 5);
            chkTopic.Name = "chkTopic";
            chkTopic.Size = new Size(90, 20);
            chkTopic.TabIndex = 10;
            chkTopic.Text = "اصلاح موضوع";
            chkTopic.UseVisualStyleBackColor = true;
            chkTopic.CheckedChanged += chkTopic_CheckedChanged;
            // 
            // tlpDiscPath
            // 
            tlpDiscPath.ColumnCount = 2;
            productionInfoPanel.SetColumnSpan(tlpDiscPath, 3);
            tlpDiscPath.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDiscPath.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDiscPath.Controls.Add(pnlNotes, 0, 0);
            tlpDiscPath.Controls.Add(pnlStoragePath, 1, 0);
            tlpDiscPath.Dock = DockStyle.Fill;
            tlpDiscPath.Location = new Point(3, 382);
            tlpDiscPath.Name = "tlpDiscPath";
            tlpDiscPath.RowCount = 1;
            tlpDiscPath.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDiscPath.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpDiscPath.Size = new Size(900, 70);
            tlpDiscPath.TabIndex = 0;
            // 
            // pnlNotes
            // 
            pnlNotes.Controls.Add(txtNotes);
            pnlNotes.Controls.Add(lblNotes);
            pnlNotes.Dock = DockStyle.Fill;
            pnlNotes.Location = new Point(453, 3);
            pnlNotes.Name = "pnlNotes";
            pnlNotes.Padding = new Padding(15, 0, 15, 0);
            pnlNotes.Size = new Size(444, 64);
            pnlNotes.TabIndex = 0;
            // 
            // txtNotes
            // 
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Location = new Point(15, 18);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(414, 46);
            txtNotes.TabIndex = 18;
            // 
            // lblNotes
            // 
            lblNotes.BackColor = Color.White;
            lblNotes.Dock = DockStyle.Top;
            lblNotes.ForeColor = Color.FromArgb(40, 52, 70);
            lblNotes.Location = new Point(15, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(414, 18);
            lblNotes.TabIndex = 0;
            lblNotes.Text = "توضیحات";
            // 
            // pnlStoragePath
            // 
            pnlStoragePath.Controls.Add(pnlpath);
            pnlStoragePath.Controls.Add(lblStoragePath);
            pnlStoragePath.Dock = DockStyle.Fill;
            pnlStoragePath.Location = new Point(3, 3);
            pnlStoragePath.Name = "pnlStoragePath";
            pnlStoragePath.Padding = new Padding(15, 0, 15, 0);
            pnlStoragePath.Size = new Size(444, 64);
            pnlStoragePath.TabIndex = 0;
            // 
            // pnlpath
            // 
            pnlpath.Controls.Add(txtStoragePath);
            pnlpath.Controls.Add(btnBrowseStorage);
            pnlpath.Dock = DockStyle.Top;
            pnlpath.Location = new Point(15, 18);
            pnlpath.Name = "pnlpath";
            pnlpath.Size = new Size(414, 42);
            pnlpath.TabIndex = 0;
            // 
            // txtStoragePath
            // 
            txtStoragePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtStoragePath.Location = new Point(81, 3);
            txtStoragePath.Name = "txtStoragePath";
            txtStoragePath.ReadOnly = true;
            txtStoragePath.RightToLeft = RightToLeft.No;
            txtStoragePath.Size = new Size(333, 24);
            txtStoragePath.TabIndex = 0;
            txtStoragePath.TabStop = false;
            // 
            // btnBrowseStorage
            // 
            btnBrowseStorage.Location = new Point(0, 0);
            btnBrowseStorage.Name = "btnBrowseStorage";
            btnBrowseStorage.Size = new Size(75, 28);
            btnBrowseStorage.TabIndex = 19;
            btnBrowseStorage.Text = "بازکردن";
            btnBrowseStorage.UseVisualStyleBackColor = true;
            // 
            // lblStoragePath
            // 
            lblStoragePath.BackColor = Color.White;
            lblStoragePath.Dock = DockStyle.Top;
            lblStoragePath.ForeColor = Color.FromArgb(40, 52, 70);
            lblStoragePath.Location = new Point(15, 0);
            lblStoragePath.Name = "lblStoragePath";
            lblStoragePath.Size = new Size(414, 18);
            lblStoragePath.TabIndex = 0;
            lblStoragePath.Text = "مسیر ذخیره‌سازی";
            // 
            // pnlBtnSave
            // 
            productionInfoPanel.SetColumnSpan(pnlBtnSave, 2);
            pnlBtnSave.Controls.Add(btnSaveBackProduction);
            pnlBtnSave.Controls.Add(btnSaveProduction);
            pnlBtnSave.Dock = DockStyle.Fill;
            pnlBtnSave.Location = new Point(306, 458);
            pnlBtnSave.Name = "pnlBtnSave";
            pnlBtnSave.Padding = new Padding(0, 0, 15, 0);
            pnlBtnSave.Size = new Size(597, 62);
            pnlBtnSave.TabIndex = 0;
            // 
            // btnSaveBackProduction
            // 
            btnSaveBackProduction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveBackProduction.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveBackProduction.Cursor = Cursors.Hand;
            btnSaveBackProduction.FlatAppearance.BorderSize = 0;
            btnSaveBackProduction.FlatStyle = FlatStyle.Flat;
            btnSaveBackProduction.ForeColor = Color.White;
            btnSaveBackProduction.Location = new Point(284, 11);
            btnSaveBackProduction.Name = "btnSaveBackProduction";
            btnSaveBackProduction.Size = new Size(140, 40);
            btnSaveBackProduction.TabIndex = 21;
            btnSaveBackProduction.Text = "ذخیره و بازگشت";
            btnSaveBackProduction.UseVisualStyleBackColor = false;
            btnSaveBackProduction.Click += btnSaveBackProduction_Click;
            // 
            // btnSaveProduction
            // 
            btnSaveProduction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveProduction.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveProduction.Cursor = Cursors.Hand;
            btnSaveProduction.FlatAppearance.BorderSize = 0;
            btnSaveProduction.FlatStyle = FlatStyle.Flat;
            btnSaveProduction.ForeColor = Color.White;
            btnSaveProduction.Location = new Point(439, 11);
            btnSaveProduction.Name = "btnSaveProduction";
            btnSaveProduction.Size = new Size(140, 40);
            btnSaveProduction.TabIndex = 20;
            btnSaveProduction.Text = "ذخیره اطلاعات";
            btnSaveProduction.UseVisualStyleBackColor = false;
            // 
            // pnlBtnCancel
            // 
            pnlBtnCancel.Controls.Add(btnCancelProduction);
            pnlBtnCancel.Dock = DockStyle.Fill;
            pnlBtnCancel.Location = new Point(3, 458);
            pnlBtnCancel.Name = "pnlBtnCancel";
            pnlBtnCancel.Padding = new Padding(0, 0, 15, 0);
            pnlBtnCancel.Size = new Size(297, 62);
            pnlBtnCancel.TabIndex = 0;
            // 
            // btnCancelProduction
            // 
            btnCancelProduction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelProduction.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelProduction.Cursor = Cursors.Hand;
            btnCancelProduction.FlatAppearance.BorderSize = 0;
            btnCancelProduction.FlatStyle = FlatStyle.Flat;
            btnCancelProduction.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelProduction.Location = new Point(164, 11);
            btnCancelProduction.Name = "btnCancelProduction";
            btnCancelProduction.Size = new Size(115, 40);
            btnCancelProduction.TabIndex = 22;
            btnCancelProduction.Text = "انصراف";
            btnCancelProduction.UseVisualStyleBackColor = false;
            // 
            // pnlTOP
            // 
            pnlTOP.Controls.Add(tlpCollection);
            pnlTOP.Controls.Add(pnlSelectContent);
            pnlTOP.Dock = DockStyle.Fill;
            pnlTOP.Location = new Point(306, 3);
            pnlTOP.Name = "pnlTOP";
            pnlTOP.Size = new Size(296, 59);
            pnlTOP.TabIndex = 4;
            // 
            // tlpCollection
            // 
            tlpCollection.ColumnCount = 2;
            tlpCollection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCollection.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30F));
            tlpCollection.Controls.Add(cmbCollection, 0, 1);
            tlpCollection.Controls.Add(lblCollection, 0, 0);
            tlpCollection.Controls.Add(btnNewCollection, 1, 1);
            tlpCollection.Dock = DockStyle.Fill;
            tlpCollection.Location = new Point(0, 0);
            tlpCollection.Margin = new Padding(0);
            tlpCollection.Name = "tlpCollection";
            tlpCollection.Padding = new Padding(15, 0, 15, 0);
            tlpCollection.RowCount = 2;
            tlpCollection.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpCollection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCollection.Size = new Size(296, 59);
            tlpCollection.TabIndex = 3;
            // 
            // cmbCollection
            // 
            cmbCollection.Dock = DockStyle.Top;
            cmbCollection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCollection.FormattingEnabled = true;
            cmbCollection.Location = new Point(48, 30);
            cmbCollection.Margin = new Padding(3, 0, 3, 3);
            cmbCollection.Name = "cmbCollection";
            cmbCollection.Size = new Size(230, 24);
            cmbCollection.TabIndex = 6;
            // 
            // lblCollection
            // 
            lblCollection.BackColor = Color.White;
            tlpCollection.SetColumnSpan(lblCollection, 2);
            lblCollection.Dock = DockStyle.Top;
            lblCollection.ForeColor = Color.FromArgb(40, 52, 70);
            lblCollection.Location = new Point(18, 0);
            lblCollection.Name = "lblCollection";
            lblCollection.Size = new Size(260, 18);
            lblCollection.TabIndex = 1;
            lblCollection.Text = "انتخاب مجموعه";
            // 
            // btnNewCollection
            // 
            btnNewCollection.Anchor = AnchorStyles.Top;
            btnNewCollection.Location = new Point(19, 30);
            btnNewCollection.Margin = new Padding(3, 0, 3, 3);
            btnNewCollection.Name = "btnNewCollection";
            btnNewCollection.Size = new Size(22, 22);
            btnNewCollection.TabIndex = 2;
            btnNewCollection.Text = "+";
            toolTip1.SetToolTip(btnNewCollection, "افزودن مجموعه جدید");
            btnNewCollection.UseVisualStyleBackColor = true;
            // 
            // pnlSelectContent
            // 
            pnlSelectContent.Controls.Add(cmbContent);
            pnlSelectContent.Controls.Add(lblContent);
            pnlSelectContent.Dock = DockStyle.Fill;
            pnlSelectContent.Location = new Point(0, 0);
            pnlSelectContent.Margin = new Padding(0);
            pnlSelectContent.Name = "pnlSelectContent";
            pnlSelectContent.Padding = new Padding(15, 0, 15, 0);
            pnlSelectContent.Size = new Size(296, 59);
            pnlSelectContent.TabIndex = 2;
            // 
            // ProductionEditPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(productionPanel);
            Controls.Add(editHeaderPanel);
            Font = new Font("Shabnam FD", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ProductionEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(946, 628);
            editHeaderPanel.ResumeLayout(false);
            productionPanel.ResumeLayout(false);
            productionInfoPanel.ResumeLayout(false);
            productionInfoPanel.PerformLayout();
            tlpProductionEnd.ResumeLayout(false);
            pnlProductionLogoFile.ResumeLayout(false);
            pnlProductionLogoFile.PerformLayout();
            pnlQuantity.ResumeLayout(false);
            pnlDuration.ResumeLayout(false);
            tplDuration.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudMinutes).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudSeconds).EndInit();
            pnlCount.ResumeLayout(false);
            tplCount.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCount).EndInit();
            pnlProductionDate.ResumeLayout(false);
            pnlBasedOn.ResumeLayout(false);
            pnlBasedOn.PerformLayout();
            gbxProductionInfo.ResumeLayout(false);
            tlpProductionInfo.ResumeLayout(false);
            pnlProductionTitle.ResumeLayout(false);
            pnlProductionTitle.PerformLayout();
            pnlProducer.ResumeLayout(false);
            pnlDescription.ResumeLayout(false);
            pnlDescription.PerformLayout();
            pnlDeliveryDate.ResumeLayout(false);
            pnlProductionFormat.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            pnlProductionBranch.ResumeLayout(false);
            pnlTopicSelection.ResumeLayout(false);
            pnlMainTopic.ResumeLayout(false);
            pnlEditTopic.ResumeLayout(false);
            pnlEditTopic.PerformLayout();
            tlpDiscPath.ResumeLayout(false);
            pnlNotes.ResumeLayout(false);
            pnlNotes.PerformLayout();
            pnlStoragePath.ResumeLayout(false);
            pnlpath.ResumeLayout(false);
            pnlpath.PerformLayout();
            pnlBtnSave.ResumeLayout(false);
            pnlBtnCancel.ResumeLayout(false);
            pnlTOP.ResumeLayout(false);
            tlpCollection.ResumeLayout(false);
            pnlSelectContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel editHeaderPanel;
        private Label lblEditTitle;
        private ComboBox cmbContent;
        private Label lblContent;
        private Label lblContentInfo;
        private Panel productionPanel;
        private TableLayoutPanel productionInfoPanel;
        private Panel pnlProductionTitle;
        private TextBox txtProductionTitle;
        private Label lblProductionTitle;
        private Panel pnlDescription;
        private TextBox txtDescription;
        private Label lblDescription;
        private Panel pnlProducer;
        private Label lblProducer;
        private ComboBox cmbProducer;
        private Panel pnlDeliveryDate;
        private DateTimePicker dtpDeliveryDate;
        private Label lblDeliveryDate;
        private Panel pnlProductionFormat;
        private ComboBox cmbProductionFormat;
        private Label lblProductionFormat;
        private Panel pnlProductionBranch;
        private ComboBox cmbBranch;
        private Label lblBranch;
        private RadioButton rdoBasedOnContent;
        private RadioButton rdoIndependentContent;
        private Panel pnlTopicSelection;
        private ComboBox cmbMainTopic;
        private Label lblMainTopic;
        private Panel pnlStoragePath;
        private Button btnBrowseStorage;
        private TextBox txtStoragePath;
        private Label lblStoragePath;
        private Panel pnlNotes;
        private TextBox txtNotes;
        private Label lblNotes;
        private ComboBox cmbSubTopic;
        private Label lblSubTopic;
        private Panel pnlBasedOn;
        private Panel pnlSelectContent;
        private Panel pnlMainTopic;
        private GroupBox gbxProductionInfo;
        private TableLayoutPanel tlpProductionInfo;
        private TableLayoutPanel tlpDiscPath;
        private Panel pnlBtnSave;
        private Button btnSaveProduction;
        private Button btnSaveBackProduction;
        private Panel pnlBtnCancel;
        private Button btnCancelProduction;
        private Label label1;
        private TableLayoutPanel tlpProductionEnd;
        private Panel pnlProductionLogoFile;
        private CheckBox chkHasNoLogoFile;
        private CheckBox chkHasLogoFile;
        private Label lblLogoFile;
        private Panel pnlQuantity;
        private Panel pnlDuration;
        private TableLayoutPanel tplDuration;
        private Panel panel1;
        private NumericUpDown nudMinutes;
        private Label lblMinutes;
        private Panel panel2;
        private NumericUpDown nudSeconds;
        private Label lblSeconds;
        private Panel pnlCount;
        private TableLayoutPanel tplCount;
        private Panel panel3;
        private NumericUpDown nudCount;
        private Label lblCount;
        private Panel pnlProductionDate;
        private DateTimePicker dtpProductionDate;
        private Label lblProductionDate;
        private Panel pnlpath;
        private TableLayoutPanel tableLayoutPanel4;
        private CheckBox chkTopic;
        private Panel pnlEditTopic;
        private Label lblProductionCode;
        private Panel pnlTOP;
        private TableLayoutPanel tlpCollection;
        private Label lblCollection;
        private Button btnNewCollection;
        private ComboBox cmbCollection;
        private ToolTip toolTip1;
    }
}
