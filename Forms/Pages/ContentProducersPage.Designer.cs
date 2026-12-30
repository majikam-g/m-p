namespace Chanel_Reports.Forms.Pages
{
    partial class ContentProducersPage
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
            producerHeaderPanel = new Panel();
            lblProducerPageDescription = new Label();
            lblProducerPageTitle = new Label();
            btnAddProducer = new Button();
            txtProducerSearch = new TextBox();
            btnOpenFolder = new Button();
            dgvProducers = new DataGridView();
            tblToolbar = new TableLayoutPanel();
            panel1 = new Panel();
            producerToolbar = new Panel();
            producerHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducers).BeginInit();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            producerToolbar.SuspendLayout();
            SuspendLayout();
            // 
            // producerHeaderPanel
            // 
            producerHeaderPanel.BackColor = Color.White;
            producerHeaderPanel.Controls.Add(lblProducerPageDescription);
            producerHeaderPanel.Controls.Add(lblProducerPageTitle);
            producerHeaderPanel.Dock = DockStyle.Top;
            producerHeaderPanel.Location = new Point(0, 0);
            producerHeaderPanel.Name = "producerHeaderPanel";
            producerHeaderPanel.Size = new Size(662, 75);
            producerHeaderPanel.TabIndex = 0;
            // 
            // lblProducerPageDescription
            // 
            lblProducerPageDescription.AutoSize = true;
            lblProducerPageDescription.Location = new Point(461, 45);
            lblProducerPageDescription.Name = "lblProducerPageDescription";
            lblProducerPageDescription.Size = new Size(198, 18);
            lblProducerPageDescription.TabIndex = 1;
            lblProducerPageDescription.Text = "ثبت، مشاهده و مدیریت تهیه‌کنندگان محتوا";
            // 
            // lblProducerPageTitle
            // 
            lblProducerPageTitle.AutoSize = true;
            lblProducerPageTitle.Location = new Point(532, 12);
            lblProducerPageTitle.Name = "lblProducerPageTitle";
            lblProducerPageTitle.Size = new Size(127, 18);
            lblProducerPageTitle.TabIndex = 0;
            lblProducerPageTitle.Text = "مدیریت تهیه‌کنندگان محتوا";
            // 
            // btnAddProducer
            // 
            btnAddProducer.Location = new Point(584, 3);
            btnAddProducer.Name = "btnAddProducer";
            btnAddProducer.Size = new Size(75, 23);
            btnAddProducer.TabIndex = 0;
            btnAddProducer.Text = "افزودن تهیه‌کننده";
            btnAddProducer.UseVisualStyleBackColor = true;
            // 
            // txtProducerSearch
            // 
            txtProducerSearch.Location = new Point(103, 30);
            txtProducerSearch.Name = "txtProducerSearch";
            txtProducerSearch.Size = new Size(100, 26);
            txtProducerSearch.TabIndex = 1;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(22, 33);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(75, 23);
            btnOpenFolder.TabIndex = 3;
            btnOpenFolder.Text = "نمایش پوشه";
            btnOpenFolder.UseVisualStyleBackColor = true;
            // 
            // dgvProducers
            // 
            dgvProducers.AllowUserToAddRows = false;
            dgvProducers.AllowUserToDeleteRows = false;
            dgvProducers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducers.Location = new Point(94, 257);
            dgvProducers.MultiSelect = false;
            dgvProducers.Name = "dgvProducers";
            dgvProducers.ReadOnly = true;
            dgvProducers.RowHeadersVisible = false;
            dgvProducers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducers.Size = new Size(376, 216);
            dgvProducers.TabIndex = 3;
            // 
            // tblToolbar
            // 
            tblToolbar.AutoSize = true;
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Controls.Add(btnAddProducer, 0, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(662, 64);
            tblToolbar.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnOpenFolder);
            panel1.Controls.Add(txtProducerSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(392, 59);
            panel1.TabIndex = 4;
            // 
            // producerToolbar
            // 
            producerToolbar.Controls.Add(tblToolbar);
            producerToolbar.Dock = DockStyle.Top;
            producerToolbar.Location = new Point(0, 75);
            producerToolbar.Name = "producerToolbar";
            producerToolbar.Size = new Size(662, 64);
            producerToolbar.TabIndex = 4;
            // 
            // ContentProducersPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvProducers);
            Controls.Add(producerToolbar);
            Controls.Add(producerHeaderPanel);
            Font = new Font("B Yekan", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            Name = "ContentProducersPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(662, 501);
            producerHeaderPanel.ResumeLayout(false);
            producerHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducers).EndInit();
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            producerToolbar.ResumeLayout(false);
            producerToolbar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel producerHeaderPanel;
        private Label lblProducerPageDescription;
        private Label lblProducerPageTitle;
        private Button btnAddProducer;
        private TextBox txtProducerSearch;
        private DataGridView dgvProducers;
        private Button btnOpenFolder;
        private TableLayoutPanel tblToolbar;
        private Panel panel1;
        private Panel producerToolbar;
    }
}
