using Chanel_Reports.Class;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Data;
using Chanel_Reports.Fonts;
using Chanel_Reports.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chanel_Reports.Forms.Pages
{
    public partial class SettingsPage : UserControl
    {
        public event Action? OpenProductionFormatsRequested;
        public event EventHandler? BranchesRequested;

        public SettingsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            settingsHeaderPanel.ApplaypnlTitlesStyle2();
            lblSettingsTitle.ApplaylblTitleStyle2();
            settingsContentPanel.ApplaypnlPageContentStyle();
            btnBranches.ApplayAddButtonOnlyStyle();
            btnProductionFormats.ApplayAddButtonOnlyStyle();
            lblProductionRootPath.ApplaylblAddEditStyle();
            lblContentRootPath.ApplaylblAddEditStyle();
            btnBrowseProductionRoot.ApplaypathButtonStyle();
            btnBrowseContentRoot.ApplaypathButtonStyle();
            btnSaveStorageSettings.ApplayAddButtonOnlyStyle();
            lblBackupFolderPath.ApplaylblAddEditStyle();
            btnBrowseBackupFolder.ApplaypathButtonStyle();
            btnSaveBackupFolder.ApplayAddButtonOnlyStyle();
            btnCreateBackup.ApplayAddButtonOnlyStyle();
            btnRestoreBackup.ApplayAddButtonOnlyStyle();

            LoadBackupFolderSetting();

            btnProductionFormats.Click += (s, e) => OpenProductionFormatsRequested?.Invoke();
            btnBranches.Click += (s, e) => BranchesRequested?.Invoke(this, EventArgs.Empty);

            btnBrowseProductionRoot.Click += btnBrowseProductionRoot_Click;
            btnBrowseContentRoot.Click += btnBrowseContentRoot_Click;
            btnSaveStorageSettings.Click += btnSaveStorageSettings_Click;

            btnBrowseBackupFolder.Click += btnBrowseBackupFolder_Click;
            btnSaveBackupFolder.Click += btnSaveBackupFolder_Click;
            btnCreateBackup.Click += btnCreateBackup_Click;
            btnRestoreBackup.Click += btnRestoreBackup_Click;

            LoadStorageSettings();
        }


        //متد بارگذاری تنظیمات
        private void LoadStorageSettings()
        {
            using var db = new AppDbContext();

            var settings = db.AppSettings
                .FirstOrDefault(x => x.Id == 1);

            if (settings == null)
            {
                string root = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "ProjectManager");

                txtProductionRootPath.Text =
                    Path.Combine(root, "تولیدات");

                txtContentRootPath.Text =
                    Path.Combine(root, "محتوا");
            }
            else
            {
                txtProductionRootPath.Text =
                    settings.ProductionRootPath;

                txtContentRootPath.Text =
                    settings.ContentRootPath;
            }
        }

        //انتخاب مسیر تولیدات
        private void btnBrowseProductionRoot_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();

            dialog.Description = "مسیر اصلی ذخیره تولیدات را انتخاب کنید";
            dialog.ShowNewFolderButton = true;

            if (Directory.Exists(txtProductionRootPath.Text))
                dialog.SelectedPath = txtProductionRootPath.Text;

            if (dialog.ShowDialog() == DialogResult.OK)
                txtProductionRootPath.Text = dialog.SelectedPath;
        }

        //انتخاب مسیر محتوا
        private void btnBrowseContentRoot_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();

            dialog.Description = "مسیر اصلی ذخیره محتوا را انتخاب کنید";
            dialog.ShowNewFolderButton = true;

            if (Directory.Exists(txtContentRootPath.Text))
                dialog.SelectedPath = txtContentRootPath.Text;

            if (dialog.ShowDialog() == DialogResult.OK)
                txtContentRootPath.Text = dialog.SelectedPath;
        }

        //ذخیره مسیر محتوا و تولید
        private void btnSaveStorageSettings_Click(object? sender, EventArgs e)
        {
            string productionPath = txtProductionRootPath.Text.Trim();
            string contentPath = txtContentRootPath.Text.Trim();

            if (string.IsNullOrWhiteSpace(productionPath) ||
                string.IsNullOrWhiteSpace(contentPath))
            {
                MessageBox.Show("هر دو مسیر باید مشخص شوند.");
                return;
            }

            try
            {
                Directory.CreateDirectory(productionPath);
                Directory.CreateDirectory(contentPath);

                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                var settings = db.AppSettings
                    .FirstOrDefault(x => x.Id == 1);

                bool isNew = settings == null;

                if (settings == null)
                {
                    settings = new AppSetting { Id = 1 };
                    db.AppSettings.Add(settings);

                    settings.ProductionRootPath = productionPath;
                    settings.ContentRootPath = contentPath;

                    db.SaveChanges();

                    ActivityLogService.Log(
                        db,
                        ActivityEntityTypes.StorageSettings,
                        settings.Id,
                        isNew,
                        "مسیرهای ذخیره‌سازی محتوا و تولید تغییر کردند.");

                    transaction.Commit();

                    MessageBox.Show(
                        "تنظیمات مسیرها با موفقیت ذخیره شد.",
                        "موفقیت",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    if (MessageBox.Show(
                        "در صورت تغییر مسیر ثبت‌های جدید در این مسیر ذخیره می شوند. آبا اطمینان دارید؟",
                        "هشدار تغییر مسیر",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        settings.ProductionRootPath = productionPath;
                        settings.ContentRootPath = contentPath;

                        db.SaveChanges();

                        ActivityLogService.Log(
                            db,
                            ActivityEntityTypes.StorageSettings,
                            settings.Id,
                            isNew,
                            "مسیرهای ذخیره‌سازی محتوا و تولید تغییر کردند.");

                        transaction.Commit();

                        MessageBox.Show(
                            "تنظیمات مسیرها با موفقیت ذخیره شد.",
                            "موفقیت",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        return;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره تنظیمات:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //پشتیبان‌گیری و بازیابی
        private void LoadBackupFolderSetting()
        {
            using var db = new AppDbContext();

            var settings = db.AppSettings
                .FirstOrDefault(x => x.Id == 1);

            txtBackupFolderPath.Text =
                settings?.BackupFolderPath ?? "";
        }

        //انتخاب پوشه
        private void btnBrowseBackupFolder_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "محل ذخیره فایل‌های پشتیبان را انتخاب کنید.",
                ShowNewFolderButton = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            txtBackupFolderPath.Text = dialog.SelectedPath;
        }

        //ذخیره مسیر
        private void btnSaveBackupFolder_Click(object? sender, EventArgs e)
        {
            string path = txtBackupFolderPath.Text.Trim();

            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show("مسیر پوشه پشتیبان را انتخاب کنید.");
                return;
            }

            try
            {
                string backupPath = Path.GetFullPath(txtBackupFolderPath.Text.Trim());

                if (string.IsNullOrWhiteSpace(txtBackupFolderPath.Text))
                {
                    MessageBox.Show("مسیر پوشه پشتیبان‌گیری را انتخاب کنید.");
                    return;
                }

                if (!Directory.Exists(backupPath))
                {
                    Directory.CreateDirectory(backupPath);
                }

                Directory.CreateDirectory(path);

                using var db = new AppDbContext();

                var settings = db.AppSettings
                    .FirstOrDefault(x => x.Id == 1);

                if (settings == null)
                {
                    settings = new AppSetting();
                    db.AppSettings.Add(settings);
                }

                settings.BackupFolderPath = backupPath;

                db.SaveChanges();

                txtBackupFolderPath.Text = settings.BackupFolderPath;

                MessageBox.Show("مسیر پشتیبان‌گیری ذخیره شد.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره مسیر پشتیبان‌گیری:\n" + ex.Message);
            }
        }

        //پشتیبان‌گیری
        private void btnCreateBackup_Click(object? sender, EventArgs e)
        {
            string path = txtBackupFolderPath.Text.Trim();

            if (string.IsNullOrWhiteSpace(path) ||
                !Directory.Exists(path))
            {
                MessageBox.Show("ابتدا مسیر معتبر پشتیبان‌گیری را ذخیره کنید.");
                return;
            }

            try
            {
                string backupFile =
                    DatabaseBackupService.CreateBackup(path);

                MessageBox.Show(
                    "پشتیبان‌گیری با موفقیت انجام شد:\n\n" +
                    backupFile,
                    "پشتیبان‌گیری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در پشتیبان‌گیری:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //بازیابی
        private void btnRestoreBackup_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "انتخاب فایل پشتیبان",
                Filter = "SQLite Backup (*.db)|*.db",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var confirm = MessageBox.Show(
                "با بازیابی این فایل، اطلاعات فعلی دیتابیس جایگزین می‌شود.\n" +
                "ابتدا از اطلاعات فعلی نسخه اضطراری گرفته خواهد شد.\n\n" +
                "آیا ادامه می‌دهید؟",
                "تأیید بازیابی",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var db = new AppDbContext();

                var settings = db.AppSettings
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == 1);

                string? backupFolder = settings?.BackupFolderPath;

                if (string.IsNullOrWhiteSpace(backupFolder) ||
                    !Directory.Exists(backupFolder))
                {
                    MessageBox.Show(
                        "پوشه پشتیبان‌گیری معتبر نیست. ابتدا مسیر آن را در تنظیمات مشخص کنید.");
                    return;
                }

                // ابتدا Context فعلی بسته شود.
                db.Dispose();

                string emergencyBackup =
                    DatabaseBackupService.CreateBackup(backupFolder);

                DatabaseBackupService.RestoreBackup(dialog.FileName);

                MessageBox.Show(
                    "بازیابی با موفقیت انجام شد.\n\n" +
                    "نسخه اضطراری اطلاعات قبلی:\n" +
                    emergencyBackup +
                    "\n\nبرای بارگذاری مجدد اطلاعات، برنامه را ببندید و دوباره اجرا کنید.",
                    "بازیابی اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "بازیابی انجام نشد:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpContentSetting.SuspendLayout();
            tlpContentSetting.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpContentSetting.ColumnCount = 2;
                tlpContentSetting.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
                tlpContentSetting.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                tlpContentSetting.ColumnCount = 1;
                tlpContentSetting.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            }
            tlpContentSetting.ResumeLayout(true);
        }

        private void SettingsPage_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
