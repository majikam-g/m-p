using Chanel_Reports.Class;
using Chanel_Reports.Data;
using Chanel_Reports.Class.Styles;
using Microsoft.EntityFrameworkCore;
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
using Chanel_Reports.Fonts;

namespace Chanel_Reports.Forms.Pages
{
    public partial class ContentEditPage : UserControl
    {
        private int? _contentId;
        private string _contentCode = string.Empty;

        public event EventHandler? CancelRequested;
        public event EventHandler? SaveCompleted;

        public ContentEditPage(int? contentId = null)
        {
            InitializeComponent();

            _contentId = contentId;

            this.Font = FontManager.Normal();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            contentInfoPanel.ApplaypnlPageContentStyle();
            btnBrowseStorage.ApplayOpenFolderButtonStyle2();
            lblContentDate.ApplaylblAddEditStyle();
            lblContentTitle.ApplaylblAddEditStyle();
            lblContentProducer.ApplaylblAddEditStyle();
            lblStoragePath.ApplaylblAddEditStyle();
            lblDescription.ApplaylblAddEditStyle();
            dtpContentDate.ApplaydatetpStyle();
            lblContentCode.Font = FontManager.Normal();

            btnBrowseStorage.Enabled = _contentId.HasValue;

            btnSaveContent.Click += btnSaveContent_Click;
            btnSaveBackContent.Click += btnSaveBackContent_Click;
            btnBrowseStorage.Click += btnBrowseStorage_Click;
            btnCancelContent.Click += btnCancelContent_Click;

            cmbMainTopic.SelectedIndexChanged += cmbMainTopic_SelectedIndexChanged;
            cmbContentProducer.SelectedIndexChanged += cmbContentProducer_SelectedIndexChanged;
            cmbMainTopic.SelectionChangeCommitted += cmbMainTopic_SelectionChangeCommitted;
            cmbSubTopic.SelectionChangeCommitted += cmbSubTopic_SelectionChangeCommitted;

            if (_contentId.HasValue)
            {
                lblEditTitle.Text = "ویرایش محتوا";
                lblEditTitle.ApplaylblTitleStyle2();
                LoadContentData(_contentId.Value);
            }
            else
            {
                lblEditTitle.Text = "ثبت محتوای جدید";

                LoadLookupData();
                dtpContentDate.Value = DateTime.Today;

                using var db = new AppDbContext();

                var settings = db.AppSettings.FirstOrDefault(x => x.Id == 1);

                lblEditTitle.ApplaylblTitleStyle2();
                _contentCode = "10" + settings.NextContentNumber;
                lblContentCode.Text = "کد محتوا: " + _contentCode;
            }
        }

        // بارگذاری تهیه‌کنندگان و موضوعات اصلی
        private void LoadLookupData(int? currentProducerId = null, int? currentMainTopicId = null)
        {
            try
            {
                using var db = new AppDbContext();

                var contentProducers = db.ContentProducers
                    .Where(x =>
                        x.IsActive ||
                        (currentProducerId.HasValue &&
                         x.Id == currentProducerId.Value))
                    .OrderBy(x => x.FullName)
                    .ToList();

                var mainTopics = db.MainTopics
                    .OrderBy(x => x.Title)
                    .ToList();

                cmbContentProducer.DataSource = null;
                cmbContentProducer.DisplayMember = nameof(ContentProducer.FullName);
                cmbContentProducer.ValueMember = nameof(ContentProducer.Id);
                cmbContentProducer.DataSource = contentProducers;
                cmbContentProducer.SelectedIndex = -1;

                cmbMainTopic.DataSource = null;
                cmbMainTopic.DisplayMember = nameof(MainTopic.Title);
                cmbMainTopic.ValueMember = nameof(MainTopic.Id);
                cmbMainTopic.DataSource = mainTopics;
                cmbMainTopic.SelectedIndex = -1;

                cmbSubTopic.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری اطلاعات اولیه:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // بارگذاری موضوعات فرعی بر اساس موضوع اصلی
        private void cmbMainTopic_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSubTopics();
        }

        private void LoadSubTopics()
        {
            cmbSubTopic.DataSource = null;

            if (cmbMainTopic.SelectedValue == null ||
                !int.TryParse(
                    cmbMainTopic.SelectedValue.ToString(),
                    out int mainTopicId))
                return;

            try
            {
                using var db = new AppDbContext();

                var subTopics = db.SubTopics
                    .Where(x => x.MainTopicId == mainTopicId)
                    .OrderBy(x => x.Title)
                    .ToList();

                cmbSubTopic.DisplayMember = nameof(SubTopic.Title);
                cmbSubTopic.ValueMember = nameof(SubTopic.Id);
                cmbSubTopic.DataSource = subTopics;
                cmbSubTopic.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری موضوعات فرعی:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbMainTopic_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (cmbMainTopic.SelectedItem is MainTopic topic &&
                !topic.IsActive)
            {
                MessageBox.Show(
                    "موضوع اصلی انتخاب‌شده غیرفعال است.\n" +
                    "در صورت تمایل می‌توانید موضوع دیگری انتخاب کنید.",
                    "هشدار موضوع غیرفعال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void cmbSubTopic_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (cmbSubTopic.SelectedItem is SubTopic subTopic &&
                !subTopic.IsActive)
            {
                MessageBox.Show(
                    "موضوع فرعی انتخاب‌شده غیرفعال است.\n" +
                    "در صورت تمایل می‌توانید موضوع دیگری انتخاب کنید.",
                    "هشدار موضوع غیرفعال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ذخیره محتوا
        private void btnSaveContent_Click(object? sender, EventArgs e)
        {
            SaveContent(false);
        }

        private void btnSaveBackContent_Click(object? sender, EventArgs e)
        {
            SaveContent(true);
        }

        private void UpdateStoragePathPreview()
        {
            if (cmbContentProducer.SelectedItem is not ContentProducer producer)
                return;

            if (string.IsNullOrWhiteSpace(_contentCode))
                return;

            try
            {
                using var db = new AppDbContext();

                var selectedProducer = db.ContentProducers
                    .FirstOrDefault(x => x.Id == producer.Id);

                if (selectedProducer == null)
                    return;

                string producerFolder =
                    GetContentProducerFolderPath(db, selectedProducer);

                txtStoragePath.Text = Path.Combine(
                    producerFolder,
                    _contentCode);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string GetContentProducerFolderPath(AppDbContext db, ContentProducer producer)
        {
            /*if (!string.IsNullOrWhiteSpace(producer.FolderPath))
                return producer.FolderPath;*/

            string rootPath =
                StorageSettingsHelper.GetContentRootPath(db);

            string folderName = string.Concat(
                producer.FullName.Select(c =>
                    Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

            return Path.Combine(rootPath, folderName);
        }

        // متد ذخیره
        private void SaveContent(bool returnAfterSave)
        {
            if (!ValidateForm())
                return;

            try
            {
                int contentProducerId = Convert.ToInt32(cmbContentProducer.SelectedValue);

                if (!EnsureContentProducerFolderTransferred(contentProducerId))
                    return;

                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                var contentProducer = db.ContentProducers
                    .FirstOrDefault(x => x.Id == contentProducerId);

                if (contentProducer == null)
                {
                    MessageBox.Show("تهیه‌کننده محتوا پیدا نشد.");
                    return;
                }

                bool isNew = !_contentId.HasValue;

                Content? content = null;

                if (_contentId.HasValue)
                {
                    content = db.Contents
                        .FirstOrDefault(x => x.Id == _contentId.Value);

                    if (content == null)
                    {
                        MessageBox.Show("اطلاعات محتوا پیدا نشد.");
                        return;
                    }

                }
                else
                {
                    content = new Content();

                    if (!contentProducer.IsActive)
                    {
                        MessageBox.Show("تهیه‌کننده انتخاب‌شده غیرفعال است.");
                        return;
                    }

                    var appSetting = db.AppSettings
                        .FirstOrDefault(x => x.Id == 1);

                    if (appSetting == null)
                    {
                        MessageBox.Show("تنظیمات برنامه پیدا نشد.");
                        return;
                    }

                    string newCode;

                    do
                    {
                        newCode = "10" + appSetting.NextContentNumber;
                        appSetting.NextContentNumber =
                            checked(appSetting.NextContentNumber + 1);
                    }
                    while (db.Contents.Any(x => x.Code == newCode));

                    content.Code = newCode;
                }

                string producerFolder =
                    GetContentProducerFolderPath(db, contentProducer);

                string storagePath = Path.Combine(
                    producerFolder,
                    content.Code);

                content.ContentDate =
                    DateOnly.FromDateTime(dtpContentDate.Value);

                content.ContentProducerId = contentProducerId;
                content.Title = txtContentTitle.Text.Trim();
                content.MainTopicId =
                    Convert.ToInt32(cmbMainTopic.SelectedValue);

                content.SubTopicId =
                    cmbSubTopic.SelectedValue == null
                        ? null
                        : Convert.ToInt32(cmbSubTopic.SelectedValue);

                content.Description = txtDescription.Text.Trim();

                content.StoragePath = storagePath;

                contentProducer.FolderPath = producerFolder;

                if (!_contentId.HasValue)
                    db.Contents.Add(content);

                db.SaveChanges();

                ActivityLogService.Log(
                    db,
                    ActivityEntityTypes.Content,
                    content.Id,
                    isNew,
                    $"محتوا «{content.Title}»");

                transaction.Commit();

                _contentId = content.Id;
                _contentCode = content.Code;

                txtStoragePath.Text = content.StoragePath;
                btnBrowseStorage.Enabled = true;
                lblEditTitle.Text = "ویرایش محتوا";
                lblEditTitle.ApplaylblTitleStyle2();

                // پوشه فقط در حالت ذخیره و بازگشت ساخته می‌شود.
                if (returnAfterSave)
                {
                    try
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "اطلاعات محتوا ذخیره شد، اما ایجاد پوشه ناموفق بود:\n\n" +
                            ex.Message +
                            "\n\nمی‌توانید از دکمه مدیریت پوشه دوباره تلاش کنید.",
                            "خطا در ایجاد پوشه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    SaveCompleted?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show(
                        "اطلاعات محتوا با موفقیت ذخیره شد.",
                        "ذخیره اطلاعات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره اطلاعات محتوا:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBrowseStorage_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!_contentId.HasValue)
                {
                    MessageBox.Show(
                        "ابتدا محتوا را ذخیره کنید.",
                        "مدیریت پوشه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                if (cmbContentProducer.SelectedValue == null ||
                    !int.TryParse(
                        cmbContentProducer.SelectedValue.ToString(),
                        out int producerId))
                {
                    MessageBox.Show("لطفاً تهیه‌کننده محتوا را انتخاب کنید.");
                    return;
                }

                // بررسی و در صورت نیاز انتقال پوشه محتوا
                if (!EnsureContentProducerFolderTransferred(producerId))
                    return;

                // دریافت مسیر به‌روز شده از دیتابیس
                using (var db = new AppDbContext())
                {
                    var content = db.Contents
                        .FirstOrDefault(x => x.Id == _contentId.Value);

                    if (content == null)
                        throw new Exception("محتوای موردنظر پیدا نشد.");

                    txtStoragePath.Text = content.StoragePath ?? "";
                }

                string storagePath = txtStoragePath.Text.Trim();

                if (string.IsNullOrWhiteSpace(storagePath))
                {
                    MessageBox.Show("مسیر پوشه محتوا مشخص نیست.");
                    return;
                }

                // اگر پوشه وجود ندارد، اجازه ایجاد می‌گیریم
                if (!Directory.Exists(storagePath))
                {
                    var result = MessageBox.Show(
                        "پوشه محتوا در مسیر زیر ایجاد خواهد شد:\n\n" +
                        storagePath +
                        "\n\nآیا موافق هستید؟",
                        "ایجاد پوشه محتوا",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;

                    Directory.CreateDirectory(storagePath);
                }

                using var folderForm = new ProductionFolderForm(storagePath);

                folderForm.ShowDialog(FindForm());

                if (!folderForm.HasFiles)
                {
                    MessageBox.Show(
                        "هیچ فایلی داخل پوشه محتوا قرار نداده‌اید.",
                        "هشدار",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بازکردن پوشه محتوا:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbContentProducer_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateStoragePathPreview();
        }

        private bool EnsureContentProducerFolderTransferred(int destinationContentProducerId)
        {
            if (!_contentId.HasValue)
                return true;

            try
            {
                string sourcePath;
                string destinationPath;
                bool hasPendingTransfer;

                using (var db = new AppDbContext())
                {
                    var content = db.Contents
                        .FirstOrDefault(x => x.Id == _contentId.Value);

                    if (content == null)
                        throw new Exception("محتوای موردنظر پیدا نشد.");

                    hasPendingTransfer = db.ContentFolderTransfers.Any(x =>
                        x.ContentId == content.Id &&
                        x.Status != "Completed");

                    if (content.ContentProducerId == destinationContentProducerId &&
                        !hasPendingTransfer)
                    {
                        txtStoragePath.Text = content.StoragePath;
                        return true;
                    }

                    var producer = db.ContentProducers
                        .FirstOrDefault(x =>
                            x.Id == destinationContentProducerId &&
                            x.IsActive);

                    if (producer == null)
                        throw new Exception("تهیه‌کننده مقصد فعال نیست.");

                    string producerFolder =
                        GetContentProducerFolderPath(db, producer);

                    sourcePath = content.StoragePath;

                    destinationPath = Path.Combine(
                        producerFolder,
                        content.Code);
                }

                bool overwriteExisting = false;

                if (hasPendingTransfer)
                {
                    MessageBox.Show(
                        "برای این محتوا یک انتقال پوشه ناتمام وجود دارد.\n" +
                        "ابتدا وضعیت انتقال قبلی را بررسی کنید.",
                        "انتقال ناتمام",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                // اگر پوشه مبدأ هنوز ساخته نشده، انتقالی لازم نیست.
                // فقط اطلاعات مسیر و تهیه‌کننده محتوا را در دیتابیس به‌روز می‌کنیم.
                if (!Directory.Exists(sourcePath))
                {
                    using var db = new AppDbContext();

                    var content = db.Contents
                        .FirstOrDefault(x => x.Id == _contentId.Value);

                    var producer = db.ContentProducers
                        .FirstOrDefault(x => x.Id == destinationContentProducerId);

                    if (content == null)
                        throw new Exception("محتوای موردنظر پیدا نشد.");

                    if (producer == null)
                        throw new Exception("تهیه‌کننده مقصد پیدا نشد.");

                    // ثبت تهیه‌کننده جدید
                    content.ContentProducerId = destinationContentProducerId;

                    // ثبت مسیر جدید محتوا
                    content.StoragePath = destinationPath;

                    // ثبت مسیر پوشه تهیه‌کننده برای استفاده‌های بعدی
                    producer.FolderPath = Path.GetDirectoryName(destinationPath)!;

                    db.SaveChanges();

                    txtStoragePath.Text = destinationPath;

                    return true;
                }

                if (Directory.Exists(destinationPath))
                {
                    var overwriteResult = MessageBox.Show(
                        "پوشه مقصد از قبل وجود دارد:\n\n" +
                        destinationPath +
                        "\n\nآیا می‌خواهید فایل‌های مبدأ در این پوشه کپی شوند و فایل‌های هم‌نام جایگزین شوند؟\n\n" +
                        "فایل‌های اضافی مقصد حذف نخواهند شد.",
                        "تأیید جایگزینی فایل‌ها",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (overwriteResult != DialogResult.Yes)
                        return false;

                    overwriteExisting = true;
                }

                var result = MessageBox.Show(
                    "برای تغییر تهیه‌کننده محتوا، پوشه محتوا و تمام فایل‌های آن باید منتقل شوند.\n\n" +
                    "مسیر مبدأ:\n" + sourcePath +
                    "\n\nمسیر مقصد:\n" + destinationPath +
                    "\n\nآیا با انتقال موافق هستید؟",
                    "تأیید انتقال پوشه محتوا",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return false;

                ContentFolderTransferService.TransferContentFolder(
                    _contentId.Value,
                    destinationContentProducerId,
                    destinationPath,
                    overwriteExisting);

                txtStoragePath.Text = destinationPath;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "انتقال پوشه محتوا کامل نشد؛ تغییرات ذخیره نخواهند شد.\n\n" +
                    ex.Message,
                    "خطا در انتقال پوشه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // بررسی صحت اطلاعات فرم
        private bool ValidateForm()
        {
            if (cmbContentProducer.SelectedValue == null)
            {
                MessageBox.Show("تهیه‌کننده محتوا را انتخاب کن.");
                cmbContentProducer.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtContentTitle.Text))
            {
                MessageBox.Show("عنوان محتوا را وارد کن.");
                txtContentTitle.Focus();
                return false;
            }

            if (cmbMainTopic.SelectedValue == null)
            {
                MessageBox.Show("موضوع اصلی را انتخاب کن.");
                cmbMainTopic.Focus();
                return false;
            }

            return true;
        }

        private void LoadContentData(int contentId)
        {
            try
            {
                using var db = new AppDbContext();

                var content = db.Contents
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == contentId);

                if (content == null)
                {
                    MessageBox.Show(
                        "اطلاعات محتوا پیدا نشد.",
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    btnSaveContent.Enabled = false;
                    btnSaveBackContent.Enabled = false;

                    CancelRequested?.Invoke(this, EventArgs.Empty);
                    return;
                }

                _contentCode = content.Code;
                lblContentCode.Text = "کد محتوا: " + _contentCode;

                // بارگذاری تهیه‌کننده و موضوع اصلی فعلی
                LoadLookupData(
                    content.ContentProducerId,
                    content.MainTopicId);

                dtpContentDate.Value =
                    content.ContentDate.ToDateTime(TimeOnly.MinValue);

                txtContentTitle.Text = content.Title;

                txtDescription.Text = content.Description;

                cmbContentProducer.SelectedValue =
                    content.ContentProducerId;

                cmbMainTopic.SelectedValue = content.MainTopicId;

                // بارگذاری و انتخاب موضوع فرعی
                LoadSubTopics();

                // انتخاب زیرموضوع ذخیره‌شده
                if (content.SubTopicId.HasValue)
                    cmbSubTopic.SelectedValue = content.SubTopicId.Value;
                else
                    cmbSubTopic.SelectedIndex = -1;

                txtStoragePath.Text = content.StoragePath ?? "";

                UpdateStoragePathPreview();

                btnBrowseStorage.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری اطلاعات محتوا:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveContent.Enabled = false;
                btnSaveBackContent.Enabled = false;
            }
        }

        private void btnCancelContent_Click(object? sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        // تغییر اندازه ها
        private void ContentEditPage_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
        private void UpdateResponsiveLayout()
        {
            contentFieldsLayout.SuspendLayout();
            contentFieldsLayout.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                contentFieldsLayout.ColumnCount = 3;
                contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                contentFieldsLayout.ColumnCount = 2;
                contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                contentFieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            contentFieldsLayout.ResumeLayout(true);
        }
    }
}
