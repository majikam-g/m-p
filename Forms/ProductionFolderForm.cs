using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Chanel_Reports.Class;

namespace Chanel_Reports.Forms
{
    public partial class ProductionFolderForm : Form
    {
        private readonly string _folderPath;
        private ExplorerBrowserHost _explorer = null!;
        private TextBox _txtFolderPath = null!;

        public bool HasFiles
        {
            get
            {
                try
                {
                    return Directory.Exists(_folderPath) &&
                        Directory.EnumerateFiles(
                            _folderPath,
                            "*",
                            SearchOption.AllDirectories
                        ).Any();
                }
                catch
                {
                    return false;
                }
            }
        }

        public ProductionFolderForm(string folderPath)
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException(
                    "مسیر پوشه تولید مشخص نشده است.");

            _folderPath = folderPath;

            BuildForm();
        }


        private void BuildForm()
        {
            Text = "پوشه تولید";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            MaximizeBox = true;
            ShowInTaskbar = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Width = 900;
            Height = 600;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(8)
            };

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            // نوار ابزار
            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };

            var btnRoot = new Button
            {
                Text = "پوشه تولید",
                Width = 110
            };

            var btnParent = new Button
            {
                Text = "یک پوشه بالاتر",
                Width = 120
            };

            var btnRefresh = new Button
            {
                Text = "تازه‌سازی",
                Width = 100
            };

            btnRoot.Click += (s, e) =>
            {
                _explorer.BrowseToFolder(_folderPath);
                _txtFolderPath.Text = _folderPath;
            };

            btnParent.Click += (s, e) =>
            {
                string currentPath =
                    _explorer.GetCurrentFolderPath();

                DirectoryInfo? parent =
                    Directory.GetParent(currentPath);

                if (parent != null)
                {
                    _explorer.BrowseToFolder(parent.FullName);
                    _txtFolderPath.Text = parent.FullName;
                }
            };

            btnRefresh.Click += (s, e) =>
            {
                string currentPath =
                    _explorer.GetCurrentFolderPath();

                _explorer.BrowseToFolder(currentPath);
                _txtFolderPath.Text = currentPath;
            };

            toolbar.Controls.Add(btnRoot);
            toolbar.Controls.Add(btnParent);
            toolbar.Controls.Add(btnRefresh);

            // مسیر پوشه
            _txtFolderPath = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Text = _folderPath,
                RightToLeft = RightToLeft.No
            };

            // مرورگر ویندوز
            _explorer = new ExplorerBrowserHost
            {
                Dock = DockStyle.Fill,
                InitialFolder = _folderPath
            };

            // دکمه‌های پایین فرم
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };

            var btnConfirm = new Button
            {
                Text = "تأیید",
                Width = 100
            };

            var btnCancel = new Button
            {
                Text = "انصراف",
                Width = 100
            };

            btnConfirm.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            buttonPanel.Controls.Add(btnConfirm);
            buttonPanel.Controls.Add(btnCancel);

            mainLayout.Controls.Add(toolbar, 0, 0);
            mainLayout.Controls.Add(_txtFolderPath, 0, 1);
            mainLayout.Controls.Add(_explorer, 0, 2);
            mainLayout.Controls.Add(buttonPanel, 0, 3);

            Controls.Add(mainLayout);

            AcceptButton = btnConfirm;
            CancelButton = btnCancel;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _explorer?.Dispose();
            base.OnFormClosed(e);
        }
    }
}

