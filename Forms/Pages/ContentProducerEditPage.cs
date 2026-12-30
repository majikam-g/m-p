using Chanel_Reports.Class;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Data;
using Chanel_Reports.Fonts;
using Chanel_Reports.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chanel_Reports.Forms.Pages
{
    public partial class ContentProducerEditPage : UserControl
    {
        private readonly int? _producerId;

        public event EventHandler? SaveCompleted;
        public event EventHandler? CancelRequested;

        public ContentProducerEditPage(int? producerId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            lblEditTitle.ApplaylblTitleStyle2();
            producerInfoPanel.ApplaypnlPageContentStyle();
            lblFullName.ApplaylblAddEditStyle();
            lblFolderPath.ApplaylblAddEditStyle();
            btnSaveContentProducer.ApplayAddButtonOnlyStyle();

            _producerId = producerId;

            btnSaveContentProducer.Click += btnSaveContentProducer_Click;
            btnCancelProducer.Click += btnCancelProducer_Click;

            // افزودن همیشه با وضعیت فعال انجام می‌شود.
            chkIsActive.Checked = true;
            chkIsActive.Visible = _producerId.HasValue;

            if (_producerId.HasValue)
            {
                lblEditTitle.Text = "ویرایش تهیه‌کننده محتوا";
                LoadProducer();
            }
            else
            {
                lblEditTitle.Text = "افزودن تهیه‌کننده محتوا";
            }

            txtFullName.TextChanged += (s, e) => UpdateFolderPathPreview();
        }

        private void LoadProducer()
        {
            try
            {
                using var db = new AppDbContext();

                var producer = db.ContentProducers
                    .FirstOrDefault(x => x.Id == _producerId!.Value);

                if (producer == null)
                {
                    MessageBox.Show("تهیه‌کننده موردنظر پیدا نشد.");
                    btnSaveContentProducer.Enabled = false;
                    return;
                }

                txtFullName.Text = producer.FullName;
                chkIsActive.Checked = producer.IsActive;

                UpdateFolderPathPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت اطلاعات تهیه‌کننده:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveContentProducer.Enabled = false;
            }
        }

        private void UpdateFolderPathPreview()
        {
            try
            {
                using var db = new AppDbContext();

                txtFolderPath.Text = GetContentProducerFolderPath(
                    db, txtFullName.Text.Trim());
            }
            catch
            {
                txtFolderPath.Clear();
            }
        }

        private string GetContentProducerFolderPath(AppDbContext db, string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return string.Empty;

            string rootPath = StorageSettingsHelper.GetContentRootPath(db);

            var invalidChars = Path.GetInvalidFileNameChars();

            string folderName = string.Concat(
                fullName.Select(c => invalidChars.Contains(c) ? '_' : c)
            ).Trim();

            return Path.Combine(rootPath, folderName);
        }

        // ذخیره
        private void btnSaveContentProducer_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("نام تهیه‌کننده را وارد کن.");
                txtFullName.Focus();
                return;
            }

            try
            {
                if (!StorageSettingsHelper.EnsureConfigured())
                    return;

                using var db = new AppDbContext();

                bool duplicateExists = db.ContentProducers.Any(x =>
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

                ContentProducer producer;
                bool isNew = !_producerId.HasValue;

                if (isNew)
                {
                    producer = new ContentProducer
                    {
                        FullName = fullName,
                        IsActive = true
                    };

                    db.ContentProducers.Add(producer);
                }
                else
                {
                    var existingProducer = db.ContentProducers
                        .FirstOrDefault(x => x.Id == _producerId.Value);

                    if (existingProducer == null)
                    {
                        MessageBox.Show("تهیه‌کننده موردنظر پیدا نشد.");
                        return;
                    }

                    producer = existingProducer;

                    producer.FullName = fullName;
                    producer.IsActive = chkIsActive.Checked;
                }

                using var transaction = db.Database.BeginTransaction();

                var folderChange = UpdateContentProducerFolderPath(db, producer);

                try
                {
                    db.SaveChanges();

                    ActivityLogService.Log(
                        db,
                        ActivityEntityTypes.ContentProducer,
                        producer.Id,
                        isNew,
                        $"تهیه‌کننده محتوا «{producer.FullName}»");

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();

                    RollbackContentProducerFolderRename(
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

        private void btnCancelProducer_Click(object? sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        //هماهنگی مسیر هنگام ذخیره و تغییر نام
        #region
        private (string OldPath, string NewPath, bool Moved)
            UpdateContentProducerFolderPath(AppDbContext db, ContentProducer producer)
        {
            string newPath = GetContentProducerFolderPathFromSettings(db, producer.FullName);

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

        private string GetContentProducerFolderPathFromSettings(AppDbContext db, string fullName)
        {
            string rootPath =
                StorageSettingsHelper.GetContentRootPath(db);

            var invalidChars = Path.GetInvalidFileNameChars();

            string folderName = string.Concat(
                fullName.Select(c => invalidChars.Contains(c) ? '_' : c)
            ).Trim();

            if (string.IsNullOrWhiteSpace(folderName))
                throw new InvalidOperationException(
                    "نام تولیدکننده معتبر نیست.");

            return Path.Combine(rootPath, folderName);
        }
        private void RollbackContentProducerFolderRename(string oldPath, string newPath, bool moved)
        {
            if (!moved)
                return;

            if (Directory.Exists(newPath) && !Directory.Exists(oldPath))
                Directory.Move(newPath, oldPath);
        }
        #endregion

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpContentProducer.SuspendLayout();
            tlpContentProducer.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpContentProducer.ColumnCount = 3;
                tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                tlpContentProducer.ColumnCount = 2;
                tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlpContentProducer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            tlpContentProducer.ResumeLayout(true);
        }

        private void tlpContentProducer_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
