namespace Chanel_Reports.Forms.Pages
{
    partial class ProductionFormatsPage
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
            formatsHeaderPanel = new Panel();
            lblFormatsDescription = new Label();
            lblFormatsTitle = new Label();
            formatsToolbar = new Panel();
            txtFormatSearch = new TextBox();
            btnAddFormat = new Button();
            dgvFormats = new DataGridView();
            tblToolbar = new TableLayoutPanel();
            panel1 = new Panel();
            formatsHeaderPanel.SuspendLayout();
            formatsToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFormats).BeginInit();
            tblToolbar.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // formatsHeaderPanel
            // 
            formatsHeaderPanel.Controls.Add(lblFormatsDescription);
            formatsHeaderPanel.Controls.Add(lblFormatsTitle);
            formatsHeaderPanel.Dock = DockStyle.Top;
            formatsHeaderPanel.Location = new Point(0, 0);
            formatsHeaderPanel.Name = "formatsHeaderPanel";
            formatsHeaderPanel.Size = new Size(716, 80);
            formatsHeaderPanel.TabIndex = 0;
            // 
            // lblFormatsDescription
            // 
            lblFormatsDescription.AutoSize = true;
            lblFormatsDescription.Location = new Point(541, 50);
            lblFormatsDescription.Name = "lblFormatsDescription";
            lblFormatsDescription.Size = new Size(172, 18);
            lblFormatsDescription.TabIndex = 1;
            lblFormatsDescription.Text = "تعریف و مدیریت انواع قالب‌های تولید";
            // 
            // lblFormatsTitle
            // 
            lblFormatsTitle.AutoSize = true;
            lblFormatsTitle.Location = new Point(602, 18);
            lblFormatsTitle.Name = "lblFormatsTitle";
            lblFormatsTitle.Size = new Size(111, 18);
            lblFormatsTitle.TabIndex = 0;
            lblFormatsTitle.Text = "مدیریت قالب‌های تولید";
            // 
            // formatsToolbar
            // 
            formatsToolbar.Controls.Add(tblToolbar);
            formatsToolbar.Dock = DockStyle.Top;
            formatsToolbar.Location = new Point(0, 80);
            formatsToolbar.Name = "formatsToolbar";
            formatsToolbar.Size = new Size(716, 65);
            formatsToolbar.TabIndex = 1;
            // 
            // txtFormatSearch
            // 
            txtFormatSearch.Location = new Point(64, 30);
            txtFormatSearch.Name = "txtFormatSearch";
            txtFormatSearch.Size = new Size(112, 26);
            txtFormatSearch.TabIndex = 1;
            // 
            // btnAddFormat
            // 
            btnAddFormat.Location = new Point(638, 3);
            btnAddFormat.Name = "btnAddFormat";
            btnAddFormat.Size = new Size(75, 23);
            btnAddFormat.TabIndex = 0;
            btnAddFormat.Text = "افزودن قالب";
            btnAddFormat.UseVisualStyleBackColor = true;
            // 
            // dgvFormats
            // 
            dgvFormats.AllowUserToAddRows = false;
            dgvFormats.AllowUserToDeleteRows = false;
            dgvFormats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFormats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFormats.Location = new Point(120, 255);
            dgvFormats.Name = "dgvFormats";
            dgvFormats.ReadOnly = true;
            dgvFormats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFormats.Size = new Size(383, 231);
            dgvFormats.TabIndex = 2;
            // 
            // tblToolbar
            // 
            tblToolbar.BackColor = Color.FromArgb(243, 246, 250);
            tblToolbar.ColumnCount = 2;
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblToolbar.Controls.Add(btnAddFormat, 0, 0);
            tblToolbar.Controls.Add(panel1, 1, 0);
            tblToolbar.Dock = DockStyle.Fill;
            tblToolbar.Location = new Point(0, 0);
            tblToolbar.Name = "tblToolbar";
            tblToolbar.RowCount = 1;
            tblToolbar.RowStyles.Add(new RowStyle());
            tblToolbar.Size = new Size(716, 65);
            tblToolbar.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtFormatSearch);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(424, 59);
            panel1.TabIndex = 4;
            // 
            // ProductionFormatsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvFormats);
            Controls.Add(formatsToolbar);
            Controls.Add(formatsHeaderPanel);
            Font = new Font("B Yekan", 9F);
            Name = "ProductionFormatsPage";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(716, 516);
            formatsHeaderPanel.ResumeLayout(false);
            formatsHeaderPanel.PerformLayout();
            formatsToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFormats).EndInit();
            tblToolbar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel formatsHeaderPanel;
        private Label lblFormatsTitle;
        private Label lblFormatsDescription;
        private Panel formatsToolbar;
        private Button btnAddFormat;
        private TextBox txtFormatSearch;
        private DataGridView dgvFormats;
        private TableLayoutPanel tblToolbar;
        private Panel panel1;
    }
}
