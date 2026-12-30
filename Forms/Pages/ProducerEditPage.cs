using Chanel_Reports.Class;
using Chanel_Reports.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chanel_Reports.Services;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Fonts;

namespace Chanel_Reports.Forms.Pages
{
    public partial class ProducerEditPage : UserControl
    {
        private readonly int? _producerId;

        public event EventHandler? SaveCompleted;
        public event EventHandler? CancelRequested;

        public ProducerEditPage(int? producerId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            lblEditTitle.ApplaylblTitleStyle2();
            producerInfoPanel.ApplaypnlPageContentStyle();
            lblFullName.ApplaylblAddEditStyle();
            lblFolderPath.ApplaylblAddEditStyle();
            btnSaveProducer.ApplayAddButtonOnlyStyle();

            _producerId = producerId;

            btnSaveProducer.Click += btnSaveProducer_Click;
            btnCancelProducer.Click += btnCancelProducer_Click;

            // افزودن همیشه با وضعیت فعال انجام می‌شود.
            chkIsActive.Checked = true;
            chkIsActive.Visible = _producerId.HasValue;

            if (_producerId.HasValue)
            {
                lblEditTitle.Text = "ویرایش تولیدکننده";
                LoadProducer();
            }
            else
            {
                lblEditTitle.Text = "افزودن تولیدکننده";
            }

            txtFullName.TextChanged += (s, e) => UpdateFolderPathPreview();

        }

        private void LoadProducer()
        {
            try
            {
                using var db = new AppDbContext();

                var producer = db.Producers
                    .FirstOrDefault(x => x.Id == _producerId!.Value);

                if (producer == null)
                {
                    MessageBox.Show("تولیدکننده موردنظر پیدا نشد.");
                    btnSaveProducer.Enabled = false;
                    return;
                }

                txtFullName.Text = producer.FullName;
                chkIsActive.Checked = producer.IsActive;

                UpdateFolderPathPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت اطلاعات تولیدکننده:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveProducer.Enabled = false;
            }
        }

        private void btnSaveProducer_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("نام تولیدکننده را وارد کن.");
                txtFullName.Focus();
                return;
            }

            try
            {
                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                bool duplicateExists = db.Producers.Any(x =>
                    x.FullName.ToLower() == fullName.ToLower()
                    && (!_producerId.HasValue ||
                        x.Id != _producerId.Value));

                if (duplicateExists)
                {
                    MessageBox.Show(
                        "این نام قبلاً ثبت شده است.",
                        "نام تکراری",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtFullName.Focus();
                    txtFullName.SelectAll();
                    return;
                }

                if (!StorageSettingsHelper.EnsureConfigured())
                    return;

                Producer producer;
                bool isNew = !_producerId.HasValue;

                if (isNew)
                {
                    producer = new Producer
                    {
                        FullName = fullName,
                        IsActive = true
                    };

                    db.Producers.Add(producer);
                }
                else
                {
                    producer = db.Producers
                        .FirstOrDefault(x => x.Id == _producerId.Value);

                    if (producer == null)
                    {
                        MessageBox.Show("تولیدکننده موردنظر پیدا نشد.");
                        return;
                    }

                    producer.FullName = fullName;
                    producer.IsActive = chkIsActive.Checked;
                }

                var folderChange = UpdateProducerFolderPath(db, producer);

                try
                {
                    db.SaveChanges();

                    ActivityLogService.Log(
                        db,
                        ActivityEntityTypes.Producer,
                        producer.Id,
                        isNew,
                        $"تولیدکننده «{producer.FullName}»");

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();

                    RollbackProducerFolderRename(
                        folderChange.OldPath,
                        folderChange.NewPath,
                        folderChange.Moved);

                    throw;
                }

                SaveCompleted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره اطلاعات:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateFolderPathPreview()
        {
            try
            {
                using var db = new AppDbContext();

                txtFolderPath.Text = GetProducerFolderPath(
                    db, txtFullName.Text.Trim());
            }
            catch
            {
                txtFolderPath.Clear();
            }
        }
        private string GetProducerFolderPath(AppDbContext db, string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return string.Empty;

            string rootPath = StorageSettingsHelper.GetProductionRootPath(db);

            var invalidChars = Path.GetInvalidFileNameChars();

            string folderName = string.Concat(
                fullName.Select(c => invalidChars.Contains(c) ? '_' : c)
            ).Trim();

            return Path.Combine(rootPath, folderName);
        }

        //هماهنگی مسیر هنگام ذخیره و تغییر نام
        #region
        private (string OldPath, string NewPath, bool Moved)
            UpdateProducerFolderPath(AppDbContext db, Producer producer)
        {
            string newPath = GetProducerFolderPathFromSettings(
                db,
                producer.FullName);

            string oldPath = producer.FolderPath ?? "";

            bool moved = false;

            if (!string.IsNullOrWhiteSpace(oldPath) &&
                Directory.Exists(oldPath) &&
                !string.Equals(
                    Path.GetFullPath(oldPath).TrimEnd('\\'),
                    Path.GetFullPath(newPath).TrimEnd('\\'),
                    StringComparison.OrdinalIgnoreCase))
            {
                if (Directory.Exists(newPath))
                {
                    throw new IOException(
                        "پوشه‌ای با نام جدید از قبل وجود دارد. ابتدا وضعیت آن را بررسی کنید.");
                }

                Directory.Move(oldPath, newPath);
                moved = true;

                var productions = db.Productions
                    .Where(x => x.ProducerId == producer.Id)
                    .ToList();

                string oldRoot = Path.GetFullPath(oldPath)
                    .TrimEnd(Path.DirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;

                foreach (var production in productions)
                {
                    if (string.IsNullOrWhiteSpace(production.StoragePath))
                        continue;

                    string productionPath = Path.GetFullPath(
                        production.StoragePath);

                    if (!productionPath.StartsWith(
                        oldRoot,
                        StringComparison.OrdinalIgnoreCase))
                        continue;

                    string relativePath = Path.GetRelativePath(
                        oldPath,
                        productionPath);

                    production.StoragePath = Path.Combine(
                        newPath,
                        relativePath);
                }
            }

            producer.FolderPath = newPath;

            return (oldPath, newPath, moved);
        }

        private string GetProducerFolderPathFromSettings(
            AppDbContext db,
            string fullName)
        {
            string rootPath =
                StorageSettingsHelper.GetProductionRootPath(db);

            var invalidChars = Path.GetInvalidFileNameChars();

            string folderName = string.Concat(
                fullName.Select(c => invalidChars.Contains(c) ? '_' : c)
            ).Trim();

            if (string.IsNullOrWhiteSpace(folderName))
                throw new InvalidOperationException(
                    "نام تولیدکننده معتبر نیست.");

            return Path.Combine(rootPath, folderName);
        }
        private void RollbackProducerFolderRename(
            string oldPath,
            string newPath,
            bool moved)
        {
            if (!moved)
                return;

            if (Directory.Exists(newPath) && !Directory.Exists(oldPath))
                Directory.Move(newPath, oldPath);
        }
        #endregion

        private void btnCancelProducer_Click(object? sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpProducer.SuspendLayout();
            tlpProducer.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpProducer.ColumnCount = 3;
                tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                tlpProducer.ColumnCount = 2;
                tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlpProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            tlpProducer.ResumeLayout(true);
        }

        private void ProducerEditPage_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
