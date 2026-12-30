namespace Chanel_Reports.Forms.Pages
{
    partial class ProducersPage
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
            producerToolbar = new Panel();
            tblToolbar = new TableLayoutPanel();
            panel1 = new Panel();
            producerHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducers).BeginInit();
            producerToolbar.SuspendLayout();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // producerHeaderPanel
            // 
            producerHeaderPanel.Controls.Add(lblProducerPageDescription);
            producerHeaderPanel.Controls.Add(lblProducerPageTitle);
            producerHeaderPanel.Dock = DockStyle.Top;
            producerHeaderPanel.Location = new Point(0, 0);
            producerHeaderPanel.Name = "producerHeaderPanel";
            producerHeaderPanel.Size = new Size(744, 75);
            producerHeaderPanel.TabIndex = 0;
            // 
            // lblProducerPageDescription
            // 
            lblProducerPageDescription.AutoSize = true;
            lblProducerPageDescription.Location = new Point(521, 54);
            lblProducerPageDescription.Name = "lblProducerPageDescription";
            lblProducerPageDescription.Size = new Size(223, 18);
            lblProducerPageDescription.TabIndex = 1;
            lblProducerPageDescription.Text = "افزودن، ویرایش و مدیریت اطلاعات تولیدکنندگان";
            // 
            // lblProducerPageTitle
            // 
            lblProducerPageTitle.AutoSize = true;
            lblProducerPageTitle.Location = new Point(639, 14);
            lblProducerPageTitle.Name = "lblProducerPageTitle";
            lblProducerPageTitle.Size = new Size(105, 18);
            lblProducerPageTitle.TabIndex = 0;
            lblProducerPageTitle.Text = "مدیریت تولیدکنندگان";
            // 
            // btnAddProducer
            // 
            btnAddProducer.Location = new Point(666, 3);
            btnAddProducer.Name = "btnAddProducer";
            btnAddProducer.Size = new Size(75, 23);
            btnAddProducer.TabIndex = 0;
            btnAddProducer.Text = "افزودن تولیدکننده";
            btnAddProducer.UseVisualStyleBackColor = true;
            // 
            // txtProducerSearch
            // 
            txtProducerSearch.Location = new Point(84, 30);
            txtProducerSearch.Name = "txtProducerSearch";
            txtProducerSearch.Size = new Size(139, 26);
            txtProducerSearch.TabIndex = 1;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(3, 33);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(75, 23);
            btnOpenFolder.TabIndex = 2;
            btnOpenFolder.Text = "نمایش پوشه";
            btnOpenFolder.UseVisualStyleBackColor = true;
            // 
            // dgvProducers
            // 
            dgvProducers.AllowUserToAddRows = false;
            dgvProducers.AllowUserToDeleteRows = false;
            dgvProducers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducers.Location = new Point(0, 260);
            dgvProducers.Name = "dgvProducers";
            dgvProducers.ReadOnly = true;
            dgvProducers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducers.Size = new Size(744, 234);
            dgvProducers.TabIndex = 2;
            // 
            // producerToolbar
            // 
            producerToolbar.Controls.Add(tblToolbar);
            producerToolbar.Dock = DockStyle.Top;
            producerToolbar.Location = new Point(0, 75);
            producerToolbar.Name = "producerToolbar";
            producerToolbar.Size = new Size(744, 65);
            producerToolbar.TabIndex = 7;
            // 
            // tblToolbar
            // 
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(btnAddProducer, 0, 0);
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(744, 65);
            tblToolbar.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnOpenFolder);
            panel1.Controls.Add(txtProducerSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(441, 59);
            panel1.TabIndex = 4;
            // 
            // ProducersPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvProducers);
            Controls.Add(producerToolbar);
            Controls.Add(producerHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ProducersPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(744, 494);
            producerHeaderPanel.ResumeLayout(false);
            producerHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducers).EndInit();
            producerToolbar.ResumeLayout(false);
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel producerHeaderPanel;
        private Label lblProducerPageTitle;
        private Label lblProducerPageDescription;
        private Button btnAddProducer;
        private TextBox txtProducerSearch;
        private DataGridView dgvProducers;
        private Button btnOpenFolder;
        private Panel producerToolbar;
        private TableLayoutPanel tblToolbar;
        private Panel panel1;
    }
}
