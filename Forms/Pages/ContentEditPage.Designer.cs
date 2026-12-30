namespace Chanel_Reports.Forms.Pages
{
    partial class ContentEditPage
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
            lblContentCode = new Label();
            lblEditTitle = new Label();
            InfoPanel = new Panel();
            contentFieldsLayout = new TableLayoutPanel();
            panel1 = new Panel();
            btnSaveBackContent = new Button();
            btnSaveContent = new Button();
            panel12 = new Panel();
            pnlStoragePath = new Panel();
            btnBrowseStorage = new Button();
            txtStoragePath = new TextBox();
            lblStoragePath = new Label();
            pnlDescription = new Panel();
            txtDescription = new TextBox();
            lblDescription = new Label();
            pnlContentDate = new Panel();
            dtpContentDate = new DateTimePicker();
            lblContentDate = new Label();
            panel2 = new Panel();
            btnCancelContent = new Button();
            pnlContentTitle = new Panel();
            txtContentTitle = new TextBox();
            lblContentTitle = new Label();
            pnlContentProducer = new Panel();
            cmbContentProducer = new ComboBox();
            lblContentProducer = new Label();
            pnlTopic = new Panel();
            cmbMainTopic = new ComboBox();
            cmbSubTopic = new ComboBox();
            lblMainTopic = new Label();
            lblSubTopic = new Label();
            contentInfoPanel = new Panel();
            editHeaderPanel.SuspendLayout();
            InfoPanel.SuspendLayout();
            contentFieldsLayout.SuspendLayout();
            panel1.SuspendLayout();
            panel12.SuspendLayout();
            pnlStoragePath.SuspendLayout();
            pnlDescription.SuspendLayout();
            pnlContentDate.SuspendLayout();
            panel2.SuspendLayout();
            pnlContentTitle.SuspendLayout();
            pnlContentProducer.SuspendLayout();
            pnlTopic.SuspendLayout();
            contentInfoPanel.SuspendLayout();
            SuspendLayout();
            // 
            // editHeaderPanel
            // 
            editHeaderPanel.BackColor = Color.White;
            editHeaderPanel.Controls.Add(lblContentCode);
            editHeaderPanel.Controls.Add(lblEditTitle);
            editHeaderPanel.Dock = DockStyle.Top;
            editHeaderPanel.Location = new Point(0, 0);
            editHeaderPanel.Name = "editHeaderPanel";
            editHeaderPanel.Padding = new Padding(0, 0, 30, 0);
            editHeaderPanel.Size = new Size(854, 65);
            editHeaderPanel.TabIndex = 0;
            // 
            // lblContentCode
            // 
            lblContentCode.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblContentCode.Font = new Font("B Yekan", 9F);
            lblContentCode.Location = new Point(639, 46);
            lblContentCode.Name = "lblContentCode";
            lblContentCode.Size = new Size(182, 18);
            lblContentCode.TabIndex = 1;
            lblContentCode.Text = "کد محتوا: ";
            lblContentCode.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEditTitle
            // 
            lblEditTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEditTitle.AutoSize = true;
            lblEditTitle.Font = new Font("B Yekan", 9F);
            lblEditTitle.Location = new Point(693, 24);
            lblEditTitle.Name = "lblEditTitle";
            lblEditTitle.Size = new Size(87, 18);
            lblEditTitle.TabIndex = 0;
            lblEditTitle.Text = "ثبت محتوای جدید";
            lblEditTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // InfoPanel
            // 
            InfoPanel.BackColor = Color.White;
            InfoPanel.Controls.Add(contentFieldsLayout);
            InfoPanel.Dock = DockStyle.Fill;
            InfoPanel.Location = new Point(0, 0);
            InfoPanel.Name = "InfoPanel";
            InfoPanel.Padding = new Padding(20);
            InfoPanel.Size = new Size(854, 496);
            InfoPanel.TabIndex = 1;
            // 
            // contentFieldsLayout
            // 
            contentFieldsLayout.ColumnCount = 2;
            contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentFieldsLayout.Controls.Add(panel1, 0, 3);
            contentFieldsLayout.Controls.Add(panel12, 1, 2);
            contentFieldsLayout.Controls.Add(pnlDescription, 0, 2);
            contentFieldsLayout.Controls.Add(pnlContentDate, 0, 0);
            contentFieldsLayout.Controls.Add(panel2, 1, 3);
            contentFieldsLayout.Controls.Add(pnlContentTitle, 1, 0);
            contentFieldsLayout.Controls.Add(pnlContentProducer, 0, 1);
            contentFieldsLayout.Controls.Add(pnlTopic, 1, 1);
            contentFieldsLayout.Dock = DockStyle.Top;
            contentFieldsLayout.Location = new Point(20, 20);
            contentFieldsLayout.Name = "contentFieldsLayout";
            contentFieldsLayout.RowCount = 4;
            contentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            contentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            contentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            contentFieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            contentFieldsLayout.Size = new Size(814, 453);
            contentFieldsLayout.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSaveBackContent);
            panel1.Controls.Add(btnSaveContent);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(410, 378);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(15, 0, 15, 0);
            panel1.Size = new Size(401, 72);
            panel1.TabIndex = 6;
            // 
            // btnSaveBackContent
            // 
            btnSaveBackContent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveBackContent.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveBackContent.Cursor = Cursors.Hand;
            btnSaveBackContent.FlatAppearance.BorderSize = 0;
            btnSaveBackContent.FlatStyle = FlatStyle.Flat;
            btnSaveBackContent.ForeColor = Color.White;
            btnSaveBackContent.Location = new Point(88, 12);
            btnSaveBackContent.Name = "btnSaveBackContent";
            btnSaveBackContent.Size = new Size(140, 38);
            btnSaveBackContent.TabIndex = 8;
            btnSaveBackContent.Text = "ذخیره و بازگشت";
            btnSaveBackContent.UseVisualStyleBackColor = false;
            // 
            // btnSaveContent
            // 
            btnSaveContent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveContent.BackColor = Color.FromArgb(48, 105, 190);
            btnSaveContent.Cursor = Cursors.Hand;
            btnSaveContent.FlatAppearance.BorderSize = 0;
            btnSaveContent.FlatStyle = FlatStyle.Flat;
            btnSaveContent.ForeColor = Color.White;
            btnSaveContent.Location = new Point(243, 12);
            btnSaveContent.Name = "btnSaveContent";
            btnSaveContent.Size = new Size(140, 38);
            btnSaveContent.TabIndex = 6;
            btnSaveContent.Text = "ذخیره اطلاعات";
            btnSaveContent.UseVisualStyleBackColor = false;
            // 
            // panel12
            // 
            panel12.Controls.Add(pnlStoragePath);
            panel12.Dock = DockStyle.Fill;
            panel12.Location = new Point(4, 254);
            panel12.Margin = new Padding(4);
            panel12.Name = "panel12";
            panel12.Size = new Size(399, 117);
            panel12.TabIndex = 5;
            // 
            // pnlStoragePath
            // 
            pnlStoragePath.Controls.Add(btnBrowseStorage);
            pnlStoragePath.Controls.Add(txtStoragePath);
            pnlStoragePath.Controls.Add(lblStoragePath);
            pnlStoragePath.Dock = DockStyle.Fill;
            pnlStoragePath.Location = new Point(0, 0);
            pnlStoragePath.Name = "pnlStoragePath";
            pnlStoragePath.Padding = new Padding(15, 0, 15, 0);
            pnlStoragePath.Size = new Size(399, 117);
            pnlStoragePath.TabIndex = 20;
            // 
            // btnBrowseStorage
            // 
            btnBrowseStorage.Location = new Point(1, 73);
            btnBrowseStorage.Name = "btnBrowseStorage";
            btnBrowseStorage.Size = new Size(89, 23);
            btnBrowseStorage.TabIndex = 7;
            btnBrowseStorage.Text = "مشاهده پوشه";
            btnBrowseStorage.UseVisualStyleBackColor = true;
            // 
            // txtStoragePath
            // 
            txtStoragePath.Dock = DockStyle.Top;
            txtStoragePath.Location = new Point(15, 35);
            txtStoragePath.Name = "txtStoragePath";
            txtStoragePath.ReadOnly = true;
            txtStoragePath.RightToLeft = RightToLeft.No;
            txtStoragePath.Size = new Size(369, 26);
            txtStoragePath.TabIndex = 1;
            // 
            // lblStoragePath
            // 
            lblStoragePath.BackColor = Color.White;
            lblStoragePath.Dock = DockStyle.Top;
            lblStoragePath.ForeColor = Color.FromArgb(40, 52, 70);
            lblStoragePath.Location = new Point(15, 0);
            lblStoragePath.Name = "lblStoragePath";
            lblStoragePath.Size = new Size(369, 35);
            lblStoragePath.TabIndex = 0;
            lblStoragePath.Text = "مسیر ذخیره‌سازی محتوا";
            lblStoragePath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDescription
            // 
            pnlDescription.Controls.Add(txtDescription);
            pnlDescription.Controls.Add(lblDescription);
            pnlDescription.Dock = DockStyle.Fill;
            pnlDescription.Location = new Point(410, 253);
            pnlDescription.Name = "pnlDescription";
            pnlDescription.Padding = new Padding(15, 0, 15, 0);
            pnlDescription.Size = new Size(401, 119);
            pnlDescription.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Dock = DockStyle.Top;
            txtDescription.Location = new Point(15, 35);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(371, 62);
            txtDescription.TabIndex = 4;
            // 
            // lblDescription
            // 
            lblDescription.Dock = DockStyle.Top;
            lblDescription.ForeColor = Color.FromArgb(40, 52, 70);
            lblDescription.Location = new Point(15, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(371, 35);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "توضیحات";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContentDate
            // 
            pnlContentDate.Controls.Add(dtpContentDate);
            pnlContentDate.Controls.Add(lblContentDate);
            pnlContentDate.Dock = DockStyle.Fill;
            pnlContentDate.Location = new Point(410, 3);
            pnlContentDate.Name = "pnlContentDate";
            pnlContentDate.Padding = new Padding(15, 0, 15, 0);
            pnlContentDate.Size = new Size(401, 119);
            pnlContentDate.TabIndex = 0;
            // 
            // dtpContentDate
            // 
            dtpContentDate.CustomFormat = "yyyy/MM/dd";
            dtpContentDate.Dock = DockStyle.Top;
            dtpContentDate.Format = DateTimePickerFormat.Custom;
            dtpContentDate.Location = new Point(15, 35);
            dtpContentDate.Name = "dtpContentDate";
            dtpContentDate.Size = new Size(371, 26);
            dtpContentDate.TabIndex = 1;
            // 
            // lblContentDate
            // 
            lblContentDate.Dock = DockStyle.Top;
            lblContentDate.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentDate.Location = new Point(15, 0);
            lblContentDate.Name = "lblContentDate";
            lblContentDate.Size = new Size(371, 35);
            lblContentDate.TabIndex = 0;
            lblContentDate.Text = "تاریخ محتوا";
            lblContentDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCancelContent);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 378);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(15, 0, 0, 0);
            panel2.Size = new Size(401, 72);
            panel2.TabIndex = 7;
            // 
            // btnCancelContent
            // 
            btnCancelContent.BackColor = Color.FromArgb(230, 235, 242);
            btnCancelContent.Cursor = Cursors.Hand;
            btnCancelContent.FlatAppearance.BorderSize = 0;
            btnCancelContent.FlatStyle = FlatStyle.Flat;
            btnCancelContent.ForeColor = Color.FromArgb(40, 52, 70);
            btnCancelContent.Location = new Point(18, 12);
            btnCancelContent.Name = "btnCancelContent";
            btnCancelContent.Size = new Size(115, 38);
            btnCancelContent.TabIndex = 9;
            btnCancelContent.Text = "انصراف";
            btnCancelContent.UseVisualStyleBackColor = false;
            btnCancelContent.Click += btnCancelContent_Click;
            // 
            // pnlContentTitle
            // 
            pnlContentTitle.Controls.Add(txtContentTitle);
            pnlContentTitle.Controls.Add(lblContentTitle);
            pnlContentTitle.Dock = DockStyle.Fill;
            pnlContentTitle.Location = new Point(3, 3);
            pnlContentTitle.Name = "pnlContentTitle";
            pnlContentTitle.Padding = new Padding(15, 0, 15, 0);
            pnlContentTitle.Size = new Size(401, 119);
            pnlContentTitle.TabIndex = 2;
            // 
            // txtContentTitle
            // 
            txtContentTitle.Dock = DockStyle.Top;
            txtContentTitle.Location = new Point(15, 35);
            txtContentTitle.Name = "txtContentTitle";
            txtContentTitle.Size = new Size(371, 26);
            txtContentTitle.TabIndex = 2;
            // 
            // lblContentTitle
            // 
            lblContentTitle.Dock = DockStyle.Top;
            lblContentTitle.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentTitle.Location = new Point(15, 0);
            lblContentTitle.Name = "lblContentTitle";
            lblContentTitle.Size = new Size(371, 35);
            lblContentTitle.TabIndex = 0;
            lblContentTitle.Text = "عنوان محتوا";
            lblContentTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContentProducer
            // 
            pnlContentProducer.Controls.Add(cmbContentProducer);
            pnlContentProducer.Controls.Add(lblContentProducer);
            pnlContentProducer.Dock = DockStyle.Fill;
            pnlContentProducer.Location = new Point(410, 128);
            pnlContentProducer.Name = "pnlContentProducer";
            pnlContentProducer.Padding = new Padding(15, 0, 15, 0);
            pnlContentProducer.Size = new Size(401, 119);
            pnlContentProducer.TabIndex = 3;
            // 
            // cmbContentProducer
            // 
            cmbContentProducer.Dock = DockStyle.Top;
            cmbContentProducer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContentProducer.FormattingEnabled = true;
            cmbContentProducer.Location = new Point(15, 35);
            cmbContentProducer.Name = "cmbContentProducer";
            cmbContentProducer.Size = new Size(371, 26);
            cmbContentProducer.TabIndex = 3;
            // 
            // lblContentProducer
            // 
            lblContentProducer.Dock = DockStyle.Top;
            lblContentProducer.ForeColor = Color.FromArgb(40, 52, 70);
            lblContentProducer.Location = new Point(15, 0);
            lblContentProducer.Name = "lblContentProducer";
            lblContentProducer.Size = new Size(371, 35);
            lblContentProducer.TabIndex = 0;
            lblContentProducer.Text = "تهیه‌کننده محتوا";
            lblContentProducer.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTopic
            // 
            pnlTopic.Controls.Add(cmbMainTopic);
            pnlTopic.Controls.Add(cmbSubTopic);
            pnlTopic.Controls.Add(lblMainTopic);
            pnlTopic.Controls.Add(lblSubTopic);
            pnlTopic.Dock = DockStyle.Fill;
            pnlTopic.Location = new Point(3, 128);
            pnlTopic.Name = "pnlTopic";
            pnlTopic.Padding = new Padding(15, 0, 15, 0);
            pnlTopic.Size = new Size(401, 119);
            pnlTopic.TabIndex = 4;
            // 
            // cmbMainTopic
            // 
            cmbMainTopic.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbMainTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMainTopic.FormattingEnabled = true;
            cmbMainTopic.Location = new Point(15, 7);
            cmbMainTopic.Name = "cmbMainTopic";
            cmbMainTopic.Size = new Size(284, 26);
            cmbMainTopic.TabIndex = 4;
            // 
            // cmbSubTopic
            // 
            cmbSubTopic.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbSubTopic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubTopic.FormattingEnabled = true;
            cmbSubTopic.Location = new Point(15, 56);
            cmbSubTopic.Name = "cmbSubTopic";
            cmbSubTopic.Size = new Size(284, 26);
            cmbSubTopic.TabIndex = 5;
            // 
            // lblMainTopic
            // 
            lblMainTopic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMainTopic.ForeColor = Color.FromArgb(40, 52, 70);
            lblMainTopic.Location = new Point(305, 2);
            lblMainTopic.Name = "lblMainTopic";
            lblMainTopic.Size = new Size(81, 35);
            lblMainTopic.TabIndex = 0;
            lblMainTopic.Text = "موضوع اصلی";
            lblMainTopic.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubTopic
            // 
            lblSubTopic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSubTopic.ForeColor = Color.FromArgb(40, 52, 70);
            lblSubTopic.Location = new Point(299, 50);
            lblSubTopic.Name = "lblSubTopic";
            lblSubTopic.Size = new Size(87, 36);
            lblSubTopic.TabIndex = 0;
            lblSubTopic.Text = "موضوع فرعی";
            lblSubTopic.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // contentInfoPanel
            // 
            contentInfoPanel.Controls.Add(InfoPanel);
            contentInfoPanel.Dock = DockStyle.Fill;
            contentInfoPanel.Location = new Point(0, 65);
            contentInfoPanel.Name = "contentInfoPanel";
            contentInfoPanel.Size = new Size(854, 496);
            contentInfoPanel.TabIndex = 2;
            // 
            // ContentEditPage
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(contentInfoPanel);
            Controls.Add(editHeaderPanel);
            Font = new Font("B Yekan", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ContentEditPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(854, 561);
            Resize += ContentEditPage_Resize;
            editHeaderPanel.ResumeLayout(false);
            editHeaderPanel.PerformLayout();
            InfoPanel.ResumeLayout(false);
            contentFieldsLayout.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel12.ResumeLayout(false);
            pnlStoragePath.ResumeLayout(false);
            pnlStoragePath.PerformLayout();
            pnlDescription.ResumeLayout(false);
            pnlDescription.PerformLayout();
            pnlContentDate.ResumeLayout(false);
            panel2.ResumeLayout(false);
            pnlContentTitle.ResumeLayout(false);
            pnlContentTitle.PerformLayout();
            pnlContentProducer.ResumeLayout(false);
            pnlTopic.ResumeLayout(false);
            contentInfoPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel editHeaderPanel;
        private Label lblEditTitle;
        private Panel InfoPanel;
        private TableLayoutPanel contentFieldsLayout;
        private Button btnSaveContent;
        private Button btnCancelContent;
        private Panel panel12;
        private Panel pnlTopic;
        private Label lblSubTopic;
        private Panel pnlContentProducer;
        private Label lblMainTopic;
        private Panel pnlContentTitle;
        private Label lblContentTitle;
        private Panel pnlDescription;
        private Label lblContentProducer;
        private Panel pnlContentDate;
        private DateTimePicker dtpContentDate;
        private Label lblContentDate;
        private ComboBox cmbContentProducer;
        private TextBox txtContentTitle;
        private ComboBox cmbSubTopic;
        private ComboBox cmbMainTopic;
        private Panel pnlStoragePath;
        private Button btnBrowseStorage;
        private TextBox txtStoragePath;
        private Label lblStoragePath;
        private Button btnSaveBackContent;
        private Panel contentInfoPanel;
        private Panel panel1;
        private Panel panel2;
        private Label lblContentCode;
        private TextBox txtDescription;
        private Label lblDescription;
    }
}
