using Chanel_Reports.Class;
using Chanel_Reports.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chanel_Reports.Services;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Fonts;
using Microsoft.VisualBasic;

namespace Chanel_Reports.Forms.Pages
{
    public partial class ProductionEditPage : UserControl
    {

        private int? _productionId;

        public event EventHandler? SaveCompleted;
        public event EventHandler? CancelRequested;

        private string _productionCode = string.Empty;

        private ComboBoxLiveSearch<ContentOption>? _contentSearch;

        private bool _loadingTopics;

        private class BranchOption
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
        }

        public ProductionEditPage(int? productionId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            ApplyStyle();

            _productionId = productionId;
            btnBrowseStorage.Enabled = _productionId.HasValue;

            dtpProductionDate.ShowCheckBox = true;
            dtpDeliveryDate.ShowCheckBox = true;

            // اتصال رویدادها
            btnSaveProduction.Click += btnSaveProduction_Click;
            btnCancelProduction.Click += btnCancelProduction_Click;
            btnBrowseStorage.Click += btnBrowseStorage_Click;
            btnNewCollection.Click += btnNewCollection_Click;

            cmbContent.SelectedIndexChanged += cmbContent_SelectedIndexChanged;
            cmbProductionFormat.SelectedIndexChanged += cmbProductionFormat_SelectedIndexChanged;
            cmbProducer.SelectedIndexChanged += cmbProducer_SelectedIndexChanged;
            //
            var db = new AppDbContext();
            if (db.Contents.Any(x => x.Id == 1))
            {
                rdoBasedOnContent.Checked = true;
            }
            else
            {
                rdoIndependentContent.Checked = true;
            }
            ProductionSourceMode_Checked(rdoBasedOnContent.Checked);

            rdoBasedOnContent.CheckedChanged += (s, e) =>
            {
                if (rdoBasedOnContent.Checked)
                    ProductionSourceMode_CheckedChanged();
            };

            rdoIndependentContent.CheckedChanged += (s, e) =>
            {
                if (rdoIndependentContent.Checked)
                    ProductionSourceMode_CheckedChanged();
            };

            //
            cmbMainTopic.SelectedIndexChanged += cmbMainTopic_SelectedIndexChanged;
            cmbMainTopic.SelectionChangeCommitted += cmbMainTopic_SelectionChangeCommitted;

            cmbSubTopic.SelectionChangeCommitted += cmbSubTopic_SelectionChangeCommitted;

            // تنظیم کنترل‌های مقدار
            ConfigureQuantityControls();

            // مقداردهی اولیه فرم
            pnlDuration.Visible = false;
            pnlCount.Visible = false;

            if (_productionId.HasValue)
                lblEditTitle.Text = "ویرایش تولید";
            else
                lblEditTitle.Text = "ثبت تولید جدید";

            //LoadBranches();
            LoadFormData();
        }

        private void cmbProducer_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateStoragePathPreview();
        }

        private void UpdateStoragePathPreview()
        {
            if (cmbProducer.SelectedItem is not LookupOption selectedProducer)
                return;

            if (string.IsNullOrWhiteSpace(_productionCode))
                return;

            try
            {
                using var db = new AppDbContext();

                var producer = db.Producers
                    .FirstOrDefault(x => x.Id == selectedProducer.Id);

                if (producer == null)
                    return;

                string producerFolder = GetProducerFolderPath(db, producer);

                txtStoragePath.Text = Path.Combine(
                    producerFolder,
                    _productionCode);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string GetProducerFolderPath(AppDbContext db, Producer producer)
        {
            /*if (!string.IsNullOrWhiteSpace(producer.FolderPath))
                return producer.FolderPath;*/

            string rootPath =
                StorageSettingsHelper.GetProductionRootPath(db);

            string folderName = string.Concat(
                producer.FullName.Select(c =>
                    Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

            return Path.Combine(rootPath, folderName);
        }

        #region تنظیمات اولیه

        private void ConfigureQuantityControls()
        {
            nudMinutes.Minimum = 0;
            nudMinutes.Maximum = 10000;
            nudMinutes.DecimalPlaces = 0;
            nudMinutes.ThousandsSeparator = true;

            nudSeconds.Minimum = 0;
            nudSeconds.Maximum = 59;
            nudSeconds.DecimalPlaces = 0;

            nudCount.Minimum = 0;
            nudCount.Maximum = 1000000;
            nudCount.DecimalPlaces = 0;
            nudCount.ThousandsSeparator = true;
        }
        #endregion

        #region بارگذاری اطلاعات فرم

        private void LoadFormData()
        {
            dtpProductionDate.Checked = false;
            dtpDeliveryDate.Checked = false;

            try
            {
                using var db = new AppDbContext();

                Production? production = null;

                var oncontent = db.Contents.FirstOrDefault(x => x.Id == 1);
                if (oncontent == null)
                {
                    rdoBasedOnContent.Checked = false;
                    rdoBasedOnContent.Enabled = false;
                    rdoIndependentContent.Checked = true;
                    ProductionSourceMode_CheckedChanged();
                }

                if (_productionId.HasValue)
                {
                    production = db.Productions
                        .FirstOrDefault(x => x.Id == _productionId.Value);

                    if (production == null)
                    {
                        MessageBox.Show(
                            "اطلاعات تولید موردنظر پیدا نشد.",
                            "خطا",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        btnSaveProduction.Enabled = false;
                        return;
                    }
                }

                if (production != null)
                {
                    _productionCode = production.Code;
                    lblProductionCode.Text = "کد تولید: " + _productionCode;
                }
                else
                {
                    var settings = db.AppSettings
                        .FirstOrDefault(x => x.Id == 1);

                    if (settings == null)
                        throw new InvalidOperationException(
                            "تنظیمات شماره‌گذاری تولیدات پیدا نشد.");

                    _productionCode = "20" + settings.NextProductionNumber;
                    lblProductionCode.Text = "کد تولید: " + _productionCode;
                }

                LoadContents(db);

                LoadMainTopics(db, production?.MainTopicId);
                LoadProducers(db, production?.ProducerId);
                LoadProductionFormats(db, production?.ProductionFormatId);
                LoadBranches(db, production?.BranchId);
                LoadProductionCollections(db);

                if (production != null)
                {
                    txtProductionTitle.Text = production.Title;
                    txtDescription.Text = production.Description ?? "";

                    txtStoragePath.Text = production.StoragePath ?? "";
                    txtNotes.Text = production.Notes ?? "";

                    if (production.ProductionDate.HasValue)
                    {
                        dtpProductionDate.Value =
                            production.ProductionDate.Value.ToDateTime(
                                TimeOnly.MinValue);

                        dtpProductionDate.Checked = true;
                    }
                    else
                    {
                        dtpProductionDate.Checked = false;
                    }

                    dtpDeliveryDate.Value =
                        production.DeliveryDate.ToDateTime(
                            TimeOnly.MinValue);

                    dtpDeliveryDate.Checked = true;

                    if (production.ContentId.HasValue)
                    {
                        rdoBasedOnContent.Checked = true;
                        cmbCollection.SelectedIndex = -1;

                        cmbContent.SelectedValue = production.ContentId.Value;

                        if (cmbContent.SelectedItem is ContentOption content)
                        {
                            // بررسی می‌کنیم آیا موضوع تولید با موضوع محتوا متفاوت است؟
                            bool hasCustomTopic =
                                production.MainTopicId != content.MainTopicId ||
                                production.SubTopicId != content.SubTopicId;

                            // وضعیت چک‌باکس را مطابق اطلاعات ذخیره‌شده تنظیم می‌کنیم
                            chkTopic.Checked = hasCustomTopic;

                            if (hasCustomTopic)
                            {
                                // بازیابی موضوعات اختصاصی ذخیره‌شده برای تولید
                                LoadProductionTopics(
                                    db,
                                    production.MainTopicId,
                                    production.SubTopicId);
                            }
                            else
                            {
                                // موضوعات تولید همان موضوعات محتوا هستند
                                ShowContentTopics(content);
                            }
                        }
                    }
                    else
                    {
                        rdoIndependentContent.Checked = true;

                        if (production.MainTopicId.HasValue)
                        {
                            LoadMainTopics(db, production.MainTopicId.Value);

                            LoadSubTopics(
                                db,
                                production.MainTopicId.Value,
                                production.SubTopicId);
                        }

                        // بازیابی مجموعه قبلی تولید
                        if (production.ProductionCollectionId.HasValue)
                        {
                            cmbCollection.SelectedValue =
                                production.ProductionCollectionId.Value;
                        }
                        else
                        {
                            cmbCollection.SelectedIndex = -1;
                        }
                    }

                    cmbProducer.SelectedValue = production.ProducerId;
                    cmbProductionFormat.SelectedValue =
                        production.ProductionFormatId;

                    chkHasLogoFile.Checked = production.HasLogoFile;
                    chkHasNoLogoFile.Checked = production.HasNoLogoFile;

                    LoadQuantity(production.Quantity);
                }
                else
                {
                    dtpProductionDate.Value = DateTime.Today;
                    dtpDeliveryDate.Value = DateTime.Today;
                }

                UpdateContentInfo();
                UpdateQuantityPanels();
                UpdateStoragePathPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری اطلاعات فرم تولید:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveProduction.Enabled = false;
            }
        }

        private void LoadContents(AppDbContext db)
        {
            var contents =
                (from content in db.Contents
                 join contentProducer in db.ContentProducers
                    on content.ContentProducerId equals contentProducer.Id
                 join mainTopic in db.MainTopics
                    on content.MainTopicId equals mainTopic.Id
                 join subTopic in db.SubTopics
                    on content.SubTopicId equals subTopic.Id into subTopicGroup
                 from subTopic in subTopicGroup.DefaultIfEmpty()
                 orderby content.Id descending
                 select new ContentOption
                 {
                     Id = content.Id,
                     Code = content.Code,
                     Title = content.Title,
                     ContentDate = content.ContentDate,
                     ContentProducerName = contentProducer.FullName,
                     MainTopicId = content.MainTopicId,
                     SubTopicId = content.SubTopicId,
                     MainTopicTitle = mainTopic.Title,
                     SubTopicTitle = subTopic.Title
                 })
                .ToList();

            _contentSearch ??= new ComboBoxLiveSearch<ContentOption>(
                cmbContent,
                nameof(ContentOption.DisplayText),
                nameof(ContentOption.Id),
                x => $"{x.Id} {x.Title}");

            _contentSearch.SetItems(contents);
        }

        private void LoadProducers(AppDbContext db, int? currentProducerId)
        {
            var producers = db.Producers
                .Where(x =>
                    x.IsActive ||
                    (currentProducerId.HasValue &&
                     x.Id == currentProducerId.Value))
                .OrderBy(x => x.FullName)
                .Select(x => new LookupOption
                {
                    Id = x.Id,
                    Title = x.FullName
                })
                .ToList();

            cmbProducer.DataSource = producers;
            cmbProducer.DisplayMember = nameof(LookupOption.Title);
            cmbProducer.ValueMember = nameof(LookupOption.Id);
        }

        private void LoadProductionFormats(AppDbContext db, int? currentFormatId)
        {
            var formats = db.ProductionFormats
                .Where(x =>
                    x.IsActive ||
                    (currentFormatId.HasValue &&
                     x.Id == currentFormatId.Value))
                .OrderBy(x => x.Title)
                .Select(x => new FormatOption
                {
                    Id = x.Id,
                    Title = x.Title,
                    QuantityUnit = x.QuantityUnit
                })
                .ToList();

            cmbProductionFormat.DataSource = formats;
            cmbProductionFormat.DisplayMember =
                nameof(FormatOption.Title);

            cmbProductionFormat.ValueMember =
                nameof(FormatOption.Id);
        }

        private void LoadBranches(AppDbContext db, int? selectedBranchId = null)
        {
            try
            {
                var branches = db.Branches
                    .AsNoTracking()
                    .Where(x => x.IsActive ||
                                (selectedBranchId.HasValue &&
                                 x.Id == selectedBranchId.Value))
                    .OrderBy(x => x.Title)
                    .ToList();

                cmbBranch.DataSource = null;
                cmbBranch.DisplayMember = "Title";
                cmbBranch.ValueMember = "Id";
                cmbBranch.DataSource = branches;

                if (selectedBranchId.HasValue)
                    cmbBranch.SelectedValue = selectedBranchId.Value;
                else
                    cmbBranch.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری شعب:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbMainTopic_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadingTopics || (rdoBasedOnContent.Checked && !chkTopic.Checked))
                return;

            if (cmbMainTopic.SelectedValue == null ||
                !int.TryParse(
                    cmbMainTopic.SelectedValue.ToString(),
                    out int mainTopicId))
            {
                cmbSubTopic.DataSource = null;
                return;
            }

            using var db = new AppDbContext();

            LoadSubTopics(db, mainTopicId);
        }

        private void LoadMainTopics(AppDbContext db, int? selectedId = null)
        {
            var topics = db.MainTopics
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .ToList();

            cmbMainTopic.DataSource = topics;
            cmbMainTopic.DisplayMember = nameof(MainTopic.Title);
            cmbMainTopic.ValueMember = nameof(MainTopic.Id);

            cmbMainTopic.SelectedIndex = -1;

            if (selectedId.HasValue)
                cmbMainTopic.SelectedValue = selectedId.Value;
        }

        private void LoadSubTopics(AppDbContext db, int mainTopicId, int? selectedId = null)
        {
            var subTopics = db.SubTopics
                .AsNoTracking()
                .Where(x => x.MainTopicId == mainTopicId)
                .OrderBy(x => x.Title)
                .ToList();

            cmbSubTopic.DataSource = subTopics;
            cmbSubTopic.DisplayMember = nameof(SubTopic.Title);
            cmbSubTopic.ValueMember = nameof(SubTopic.Id);

            cmbSubTopic.SelectedIndex = -1;

            if (selectedId.HasValue)
                cmbSubTopic.SelectedValue = selectedId.Value;
        }

        private void LoadProductionCollections(AppDbContext db, int? selectedId = null)
        {
            var collections = db.ProductionCollections
                .OrderBy(x => x.Title)
                .ToList();

            // گزینه بدون مجموعه
            collections.Insert(0, new ProductionCollection
            {
                Id = 0,
                Title = "-- بدون مجموعه --"
            });

            cmbCollection.DataSource = null;
            cmbCollection.DisplayMember = "Title";
            cmbCollection.ValueMember = "Id";
            cmbCollection.DataSource = collections;

            cmbCollection.SelectedValue = selectedId ?? 0;
        }
        #endregion

        #region اطلاعات محتوای مرتبط
        private void cmbContent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_contentSearch?.IsUpdating == true)
                return;

            UpdateContentInfo();
        }

        private void UpdateContentInfo()
        {
            //var con = new ContentOption content;
            if (cmbContent.SelectedItem is not ContentOption content)
            {
                if (rdoBasedOnContent.Checked)
                {
                    lblContentInfo.Text = "محتوایی انتخاب نشده است.";
                    return;
                }
                else
                {
                    lblContentInfo.Text = "تولید مستقل از محتوا است.";
                    return;
                }
            }

            lblContentInfo.Text =
                $"کد محتوا: {content.Code} - " +
                $"تاریخ محتوا: {FormatPersianDate(content.ContentDate)} - " +
                $"تهیه‌کننده محتوا: {content.ContentProducerName} - " +
                $"موضوع اصلی: {content.MainTopicTitle} - " +
                $"موضوع فرعی: {content.SubTopicTitle}";

            // نمایش موضوعات مرتبط با محتوا
            if (!chkTopic.Checked)
            {
                ShowContentTopics(content);
            }

        }

        // فراخوانی موضوعات محتوا
        private void ShowContentTopics(ContentOption content)
        {
            try
            {
                _loadingTopics = true;

                using var db = new AppDbContext();

                LoadMainTopics(db, content.MainTopicId);

                // در حالت مبتنی بر محتوا فقط موضوع فرعی همین محتوا نمایش داده شود.
                var subTopics = db.SubTopics
                    .AsNoTracking()
                    .Where(x =>
                        x.MainTopicId == content.MainTopicId &&
                        content.SubTopicId.HasValue &&
                        x.Id == content.SubTopicId.Value)
                    .ToList();

                cmbSubTopic.DataSource = null;
                cmbSubTopic.DisplayMember = "Title";
                cmbSubTopic.ValueMember = "Id";
                cmbSubTopic.DataSource = subTopics;
                cmbSubTopic.SelectedIndex =
                    subTopics.Count > 0 ? 0 : -1;
            }
            finally
            {
                _loadingTopics = false;
            }
        }

        private static string FormatPersianDate(DateOnly date)
        {
            PersianCalendar calendar = new PersianCalendar();

            DateTime dateTime = date.ToDateTime(TimeOnly.MinValue);

            return
                $"{calendar.GetYear(dateTime):0000}/" +
                $"{calendar.GetMonth(dateTime):00}/" +
                $"{calendar.GetDayOfMonth(dateTime):00}";
        }
        #endregion

        #region مدیریت مقدار تولید
        private void cmbProductionFormat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateQuantityPanels();
        }

        private void UpdateQuantityPanels()
        {

            if (cmbProductionFormat.SelectedItem is not FormatOption format)
            {
                pnlDuration.Visible = false;
                pnlCount.Visible = false;
                return;
            }

            bool isDuration =
                string.Equals(
                    format.QuantityUnit,
                    "Minute",
                    StringComparison.OrdinalIgnoreCase);

            bool isCount =
                string.Equals(
                    format.QuantityUnit,
                    "Count",
                    StringComparison.OrdinalIgnoreCase);

            pnlDuration.Visible = isDuration;
            pnlCount.Visible = isCount;

            if (isDuration)
            {
                pnlDuration.BringToFront();
                nudMinutes.Focus();
            }
            else if (isCount)
            {
                pnlCount.BringToFront();
                nudCount.Focus();
            }
        }

        private void LoadQuantity(decimal quantity)
        {
            if (cmbProductionFormat.SelectedItem is not FormatOption format)
                return;

            if (string.Equals(
                format.QuantityUnit,
                "Minute",
                StringComparison.OrdinalIgnoreCase))
            {
                int totalSeconds = decimal.ToInt32(
                    Math.Round(quantity, 0, MidpointRounding.AwayFromZero));

                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;

                nudMinutes.Value = Math.Min(
                    minutes,
                    (int)nudMinutes.Maximum);

                nudSeconds.Value = seconds;
            }
            else if (string.Equals(
                format.QuantityUnit,
                "Count",
                StringComparison.OrdinalIgnoreCase))
            {
                nudCount.Value = Math.Min(
                    quantity,
                    nudCount.Maximum);
            }
        }

        private decimal GetQuantity()
        {
            if (cmbProductionFormat.SelectedItem is not FormatOption format)
                throw new InvalidOperationException(
                    "قالب تولید را انتخاب کن.");

            if (string.Equals(
                format.QuantityUnit,
                "Minute",
                StringComparison.OrdinalIgnoreCase))
            {
                // تبدیل دقیقه و ثانیه به ثانیه
                return (nudMinutes.Value * 60) + nudSeconds.Value;
            }

            if (string.Equals(
                format.QuantityUnit,
                "Count",
                StringComparison.OrdinalIgnoreCase))
            {
                return nudCount.Value;
            }

            throw new InvalidOperationException(
                "واحد مقدار این قالب تولید معتبر نیست.");
        }

        #endregion

        // دکمه ها
        #region دکمه ها
        private void btnBrowseStorage_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbProducer.SelectedValue == null ||
                    !int.TryParse(
                        cmbProducer.SelectedValue.ToString(),
                        out int producerId))
                {
                    MessageBox.Show("لطفاً تولیدکننده را انتخاب کنید.");
                    return;
                }

                // ابتدا انتقال پوشه را بررسی و در صورت نیاز انجام می‌دهیم
                if (!EnsureProducerFolderTransferred(producerId))
                    return;

                string storagePath = txtStoragePath.Text.Trim();

                if (string.IsNullOrWhiteSpace(storagePath))
                {
                    MessageBox.Show("مسیر پوشه تولید مشخص نیست.");
                    return;
                }

                // اگر پوشه وجود ندارد، اجازه ایجاد می‌گیریم
                if (!Directory.Exists(storagePath))
                {
                    var result = MessageBox.Show(
                        "پوشه تولید در مسیر زیر ایجاد خواهد شد:\n\n" +
                        storagePath +
                        "\n\nآیا موافق هستید؟",
                        "ایجاد پوشه تولید",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                        return;

                    Directory.CreateDirectory(storagePath);
                }

                using var folderForm =
                    new ProductionFolderForm(storagePath);

                DialogResult dialogResult =
                    folderForm.ShowDialog(FindForm());

                if (!folderForm.HasFiles)
                {
                    MessageBox.Show(
                        "هیچ فایلی داخل پوشه تولید قرار نداده‌اید.",
                        "هشدار",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بازکردن پوشه تولید:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSaveProduction_Click(object? sender, EventArgs e)
        {
            SaveProduction(false);
        }

        private void btnSaveBackProduction_Click(object sender, EventArgs e)
        {
            SaveProduction(true);
        }

        private void btnNewCollection_Click(object sender, EventArgs e)
        {
            string title = Interaction.InputBox(
                "نام مجموعه جدید را وارد کنید:",
                "افزودن مجموعه جدید",
                "").Trim();

            if (string.IsNullOrWhiteSpace(title))
                return;

            using var db = new AppDbContext();

            bool exists = db.ProductionCollections
                .Any(x => x.Title == title);

            if (exists)
            {
                MessageBox.Show(
                    "مجموعه‌ای با این نام قبلاً ثبت شده است.",
                    "تکراری بودن نام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var collection = new ProductionCollection
            {
                Title = title
            };

            db.ProductionCollections.Add(collection);
            db.SaveChanges();

            LoadProductionCollections(db, collection.Id);

            MessageBox.Show(
                "مجموعه با موفقیت ثبت شد.",
                "ثبت مجموعه",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        #endregion

        // ذخیره
        #region ذخیره اطلاعات
        private void SaveProduction(bool returnAfterSave)
        {
            if (!ValidateForm())
                return;

            try
            {
                int? contentId = null;
                int? mainTopicId = null;
                int? subTopicId = null;
                int? productionCollectionId = null;

                if (rdoBasedOnContent.Checked)
                {
                    if (cmbContent.SelectedItem is not ContentOption selectedContent)
                        return;

                    contentId = selectedContent.Id;
                    productionCollectionId = null;

                    if (chkTopic.Checked)
                    {
                        // موضوعات انتخاب‌شده برای تولید
                        mainTopicId = Convert.ToInt32(cmbMainTopic.SelectedValue);

                        subTopicId = cmbSubTopic.SelectedValue == null
                            ? null
                            : Convert.ToInt32(cmbSubTopic.SelectedValue);
                    }
                    else
                    {
                        // موضوعات خود محتوا
                        mainTopicId = selectedContent.MainTopicId;
                        subTopicId = selectedContent.SubTopicId;
                    }
                }
                else
                {
                    // تولید مستقل از محتوا؛ منطق قبلی
                    contentId = null;

                    int selectedCollectionId = Convert.ToInt32(cmbCollection.SelectedValue);
                    productionCollectionId = selectedCollectionId == 0 ? null : selectedCollectionId;

                    mainTopicId = Convert.ToInt32(cmbMainTopic.SelectedValue);

                    subTopicId = cmbSubTopic.SelectedValue == null
                        ? null
                        : Convert.ToInt32(cmbSubTopic.SelectedValue);
                }

                int producerId = Convert.ToInt32(cmbProducer.SelectedValue);
                int formatId = Convert.ToInt32(cmbProductionFormat.SelectedValue);

                if (!EnsureProducerFolderTransferred(producerId))
                    return;

                decimal quantity = GetQuantity();

                DateOnly? productionDate = dtpProductionDate.Checked
                    ? DateOnly.FromDateTime(dtpProductionDate.Value)
                    : null;

                DateOnly deliveryDate =
                    DateOnly.FromDateTime(dtpDeliveryDate.Value);

                if (cmbBranch.SelectedValue == null ||
                    !int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    MessageBox.Show("لطفاً شعبه را انتخاب کنید.");
                    cmbBranch.Focus();
                    return;
                }

                string storagePath;

                using (var db = new AppDbContext())
                using (var transaction = db.Database.BeginTransaction())
                {
                    // بررسی مجموعه انتخاب شده
                    if (productionCollectionId.HasValue && !db.ProductionCollections.Any(x => x.Id == productionCollectionId.Value))
                    {
                        MessageBox.Show("مجموعه انتخاب‌شده معتبر نیست.");
                        return;
                    }
                    // بررسی مجاز بودن تولیدکننده
                    bool producerIsValid = db.Producers.Any(x =>
                        x.Id == producerId &&
                        (x.IsActive ||
                         (_productionId.HasValue &&
                          x.Id == db.Productions
                              .Where(p => p.Id == _productionId.Value)
                              .Select(p => p.ProducerId)
                              .FirstOrDefault())));

                    if (!producerIsValid)
                    {
                        MessageBox.Show("تولیدکننده انتخاب‌شده فعال نیست.");
                        return;
                    }

                    // بررسی مجاز بودن قالب
                    bool formatIsValid = db.ProductionFormats.Any(x =>
                        x.Id == formatId &&
                        (x.IsActive ||
                         (_productionId.HasValue &&
                          x.Id == db.Productions
                              .Where(p => p.Id == _productionId.Value)
                              .Select(p => p.ProductionFormatId)
                              .FirstOrDefault())));

                    if (!formatIsValid)
                    {
                        MessageBox.Show("قالب تولید انتخاب‌شده فعال نیست.");
                        return;
                    }

                    Production? production;

                    bool isNew = !_productionId.HasValue;

                    if (_productionId.HasValue)
                    {
                        production = db.Productions
                            .FirstOrDefault(x => x.Id == _productionId.Value);

                        if (production == null)
                        {
                            MessageBox.Show("تولید موردنظر پیدا نشد.");
                            return;
                        }

                        // فعلاً تغییر تولیدکننده مجاز نیست.
                        // بعداً همراه با انتقال امن پوشه پیاده‌سازی می‌کنیم.
                        if (production.ProducerId != producerId)
                        {
                            MessageBox.Show(
                                "برای تغییر تولیدکننده ابتدا باید انتقال پوشه تولید انجام شود.",
                                "تغییر تولیدکننده",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                    else
                    {
                        var settings = db.AppSettings
                            .FirstOrDefault(x => x.Id == 1);

                        if (settings == null)
                        {
                            MessageBox.Show("تنظیمات شماره‌گذاری تولیدات پیدا نشد.");
                            return;
                        }

                        _productionCode = "20" + settings.NextProductionNumber;
                        lblProductionCode.Text = "کد تولید: " + _productionCode;

                        production = new Production
                        {
                            Code = _productionCode
                        };

                        settings.NextProductionNumber++;

                        db.Productions.Add(production);
                    }

                    var selectedProducer = db.Producers
                        .FirstOrDefault(x => x.Id == producerId);

                    if (selectedProducer == null)
                    {
                        MessageBox.Show("تولیدکننده پیدا نشد.");
                        return;
                    }

                    string producerFolder = GetProducerFolderPath(db, selectedProducer);

                    storagePath = Path.Combine(producerFolder, production.Code);

                    production.ContentId = contentId;
                    production.MainTopicId = mainTopicId;
                    production.SubTopicId = subTopicId;
                    production.Title = txtProductionTitle.Text.Trim();
                    production.Description = txtDescription.Text.Trim();
                    production.ProducerId = producerId;
                    production.ProductionFormatId = formatId;
                    production.Quantity = quantity;
                    production.ProductionDate = productionDate;
                    production.DeliveryDate = deliveryDate;
                    production.StoragePath = storagePath;
                    production.Notes = txtNotes.Text.Trim();
                    production.BranchId = branchId;
                    production.HasLogoFile = chkHasLogoFile.Checked;
                    production.HasNoLogoFile = chkHasNoLogoFile.Checked;
                    production.ProductionCollectionId = productionCollectionId;

                    selectedProducer.FolderPath = producerFolder;

                    // پوشه فیزیکی اینجا ساخته نمی‌شود.
                    db.SaveChanges();

                    ActivityLogService.Log(
                        db,
                        ActivityEntityTypes.Production,
                        production.Id,
                        isNew,
                        $"تولید با کد «{production.Code}»");

                    _productionId = production.Id;
                    _productionCode = production.Code;

                    transaction.Commit();


                }

                // نمایش مسیر ذخیره‌شده
                txtStoragePath.Text = storagePath;

                // بعد از اولین ذخیره، دکمه مدیریت پوشه فعال می‌شود.
                btnBrowseStorage.Enabled = true;

                // فقط در حالت ذخیره و بازگشت، پوشه ساخته می‌شود.
                if (returnAfterSave)
                {
                    try
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "اطلاعات تولید ذخیره شد، اما ایجاد پوشه ناموفق بود:\n\n" +
                            ex.Message +
                            "\n\nمی‌توانید از دکمه مدیریت پوشه دوباره تلاش کنید.",
                            "خطا در ایجاد پوشه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    SaveCompleted?.Invoke(this, EventArgs.Empty);
                    return;
                }

                MessageBox.Show(
                    "اطلاعات تولید با موفقیت ذخیره شد.",
                    "ذخیره",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره اطلاعات تولید:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool EnsureProducerFolderTransferred(int destinationProducerId)
        {
            if (!_productionId.HasValue)
                return true;

            try
            {
                string sourcePath;
                string destinationPath;
                bool hasPendingTransfer;

                using (var db = new AppDbContext())
                {
                    var production = db.Productions
                        .FirstOrDefault(x => x.Id == _productionId.Value);

                    if (production == null)
                        throw new Exception("تولید موردنظر پیدا نشد.");

                    hasPendingTransfer = db.FolderTransfers.Any(x =>
                        x.ProductionId == production.Id &&
                        x.Status != "Completed");

                    if (production.ProducerId == destinationProducerId &&
                        !hasPendingTransfer)
                    {
                        txtStoragePath.Text = production.StoragePath;
                        return true;
                    }

                    var producer = db.Producers
                        .FirstOrDefault(x =>
                            x.Id == destinationProducerId &&
                            x.IsActive);

                    if (producer == null)
                        throw new Exception("تولیدکننده مقصد فعال نیست.");

                    string producerFolder =
                        GetProducerFolderPath(db, producer);

                    sourcePath = production.StoragePath;

                    destinationPath = Path.Combine(
                        producerFolder,
                        production.Code);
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
                if (!Directory.Exists(sourcePath))
                {
                    using var db = new AppDbContext();

                    var production = db.Productions
                        .FirstOrDefault(x => x.Id == _productionId.Value);

                    var producer = db.Producers
                        .FirstOrDefault(x => x.Id == destinationProducerId);

                    if (production == null)
                        throw new Exception("تولید موردنظر پیدا نشد.");

                    if (producer == null)
                        throw new Exception("تولیدکننده مقصد پیدا نشد.");

                    production.ProducerId = destinationProducerId;
                    production.StoragePath = destinationPath;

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
                    "برای تغییر تولیدکننده، پوشه تولید و تمام فایل‌های آن باید منتقل شوند.\n\n" +
                    "مسیر مبدأ:\n" + sourcePath +
                    "\n\nمسیر مقصد:\n" + destinationPath +
                    "\n\nآیا با انتقال موافق هستید؟",
                    "تأیید انتقال پوشه تولید",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return false;

                FolderTransferService.TransferProductionFolder(
                    _productionId.Value,
                    destinationProducerId,
                    destinationPath,
                    overwriteExisting);

                txtStoragePath.Text = destinationPath;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "انتقال پوشه تولید کامل نشد؛ تغییرات ذخیره نخواهند شد.\n\n" +
                    ex.Message,
                    "خطا در انتقال پوشه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private bool ValidateForm()
        {
            if (rdoBasedOnContent.Checked)
            {
                if (cmbContent.SelectedItem is not ContentOption)
                {
                    MessageBox.Show("محتوای مرتبط را انتخاب کن.");
                    cmbContent.Focus();
                    return false;
                }

                if (chkTopic.Checked && cmbMainTopic.SelectedValue == null)
                {
                    MessageBox.Show("موضوع اصلی تولید را انتخاب کن.");
                    cmbMainTopic.Focus();
                    return false;
                }
            }
            else
            {
                if (cmbMainTopic.SelectedValue == null)
                {
                    MessageBox.Show("موضوع اصلی را انتخاب کن.");
                    cmbMainTopic.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(txtProductionTitle.Text))
            {
                MessageBox.Show("عنوان تولید را وارد کن.");
                txtProductionTitle.Focus();
                return false;
            }

            if (cmbProducer.SelectedValue == null)
            {
                MessageBox.Show("تولیدکننده را انتخاب کن.");
                cmbProducer.Focus();
                return false;
            }

            if (cmbProductionFormat.SelectedValue == null)
            {
                MessageBox.Show("قالب تولید را انتخاب کن.");
                cmbProductionFormat.Focus();
                return false;
            }

            if (!dtpDeliveryDate.Checked)
            {
                MessageBox.Show(
                    "لطفاً تاریخ تحویل را انتخاب کنید.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dtpDeliveryDate.Focus();
                return false;
            }

            if (dtpDeliveryDate.Value.Date > dtpProductionDate.Value.Date)
            {
                MessageBox.Show(
                    "تاریخ تولید نمی‌تواند قبل از تاریخ تحویل باشد.",
                    "بررسی تاریخ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dtpDeliveryDate.Focus();
                return false;
            }

            if (dtpProductionDate.Checked &&
                dtpProductionDate.Value.Date < dtpDeliveryDate.Value.Date)
            {
                MessageBox.Show(
                    "تاریخ تولید نباید قبل از تاریخ تحویل باشد.",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dtpProductionDate.Focus();
                return false;
            }

            if (dtpProductionDate.Checked)
            {
                if (chkHasLogoFile.Checked == false && chkHasNoLogoFile.Checked == false)
                {
                    MessageBox.Show(
                        "وضعیت لوگوی فایل را به درستی انتخاب کنید.",
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    dtpProductionDate.Focus();
                    return false;
                }

                if (cmbProductionFormat.SelectedItem is FormatOption format)
                {
                    if (string.Equals(
                        format.QuantityUnit,
                        "Minute",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        if (nudMinutes.Value == 0 && nudSeconds.Value == 0)
                        {
                            MessageBox.Show("مدت‌زمان تولید را وارد کن.");
                            nudMinutes.Focus();
                            return false;
                        }
                    }
                    else if (string.Equals(
                        format.QuantityUnit,
                        "Count",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        if (nudCount.Value <= 0)
                        {
                            MessageBox.Show("تعداد تولید را وارد کن.");
                            nudCount.Focus();
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("واحد قالب تولید تعریف نشده است.");
                        cmbProductionFormat.Focus();
                        return false;
                    }
                }
            }

            return true;
        }

        #endregion

        #region انصراف

        private void btnCancelProduction_Click(
            object? sender,
            EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        #endregion

        #region کلاس‌های کمکی
        private class ContentOption
        {
            public int Id { get; set; }

            public string Code { get; set; } = "";

            public string Title { get; set; } = "";

            public DateOnly ContentDate { get; set; }

            public string ContentProducerName { get; set; } = "";

            public int MainTopicId { get; set; }

            public int? SubTopicId { get; set; }

            public string MainTopicTitle { get; set; } = "";

            public string SubTopicTitle { get; set; } = "";

            public string DisplayText => Title;
        }

        private class LookupOption
        {
            public int Id { get; set; }

            public string Title { get; set; } = "";
        }

        private class FormatOption
        {
            public int Id { get; set; }

            public string Title { get; set; } = "";

            public string QuantityUnit { get; set; } = "";
        }
        #endregion

        private void ProductionSourceMode_CheckedChanged()
        {
            bool basedOnContent = rdoBasedOnContent.Checked;

            ProductionSourceMode_Checked(basedOnContent);

            // نمایش کنترل‌های محتوا یا مجموعه
            pnlSelectContent.Visible = basedOnContent;
            tlpCollection.Visible = !basedOnContent;

            if (basedOnContent)
            {
                cmbMainTopic.SelectedIndex = -1;
                cmbSubTopic.DataSource = null;
                chkTopic.Enabled = true;

                UpdateContentInfo();
            }
            else
            {
                cmbContent.SelectedIndex = -1;
                chkTopic.Enabled = false;
                lblContentInfo.Text = "تولید مستقل از محتوا است.";

                LoadIndependentTopics();

                int? selectedCollectionId = cmbCollection.SelectedValue is int id ? id : null;
                using var db = new AppDbContext();
                LoadProductionCollections(db, selectedCollectionId);
            }
        }

        private void ProductionSourceMode_Checked(bool basedOnContent)
        {
            tlpCollection.Visible = !basedOnContent;
            pnlSelectContent.Visible = basedOnContent;
            cmbContent.Enabled = basedOnContent;

            // موضوعات در حالت مبتنی بر محتوا فقط نمایشی هستند.
            cmbMainTopic.Enabled = !basedOnContent || chkTopic.Checked;
            cmbSubTopic.Enabled = !basedOnContent || chkTopic.Checked;

            if (!basedOnContent)
            {
                cmbContent.SelectedIndex = -1;
            }
        }

        private void LoadIndependentTopics()
        {
            try
            {
                _loadingTopics = true;

                using var db = new AppDbContext();

                LoadMainTopics(db);

                cmbSubTopic.DataSource = null;
                cmbSubTopic.SelectedIndex = -1;
            }
            finally
            {
                _loadingTopics = false;
            }
        }

        // هشدار غیرفعال بودن موضوع اصلی
        private void cmbMainTopic_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (rdoBasedOnContent.Checked && !chkTopic.Checked)
                return;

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

        // هشدار غیرفعال بودن موضوع فرعی
        private void cmbSubTopic_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (rdoBasedOnContent.Checked && !chkTopic.Checked)
                return;

            if (cmbSubTopic.SelectedItem is SubTopic topic &&
                !topic.IsActive)
            {
                MessageBox.Show(
                    "موضوع فرعی انتخاب‌شده غیرفعال است.\n" +
                    "در صورت تمایل می‌توانید موضوع دیگری انتخاب کنید.",
                    "هشدار موضوع غیرفعال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // متد چک باکس اصلاح موضوع
        private void chkTopic_CheckedChanged(object sender, EventArgs e)
        {
            // این قابلیت فقط برای تولید مبتنی بر محتواست.
            if (!rdoBasedOnContent.Checked)
                return;

            if (chkTopic.Checked)
            {
                // اجازه تغییر موضوعات
                cmbMainTopic.Enabled = true;
                cmbSubTopic.Enabled = true;

                if (cmbContent.SelectedItem is ContentOption content)
                {
                    // ابتدا موضوعات محتوا را به عنوان مقدار اولیه قرار بده
                    using var db = new AppDbContext();

                    LoadProductionTopics(
                        db,
                        content.MainTopicId,
                        content.SubTopicId);
                }
                else
                {
                    // هنوز محتوایی انتخاب نشده است
                    using var db = new AppDbContext();

                    _loadingTopics = true;
                    try
                    {
                        LoadMainTopics(db);
                        cmbSubTopic.DataSource = null;
                        cmbSubTopic.SelectedIndex = -1;
                    }
                    finally
                    {
                        _loadingTopics = false;
                    }
                }
            }
            else
            {
                // موضوعات دوباره از محتوای انتخاب‌شده خوانده شوند
                cmbMainTopic.Enabled = false;
                cmbSubTopic.Enabled = false;

                if (cmbContent.SelectedItem is ContentOption content)
                {
                    ShowContentTopics(content);
                }
                else
                {
                    cmbMainTopic.SelectedIndex = -1;
                    cmbSubTopic.DataSource = null;
                }
            }
        }

        private void LoadProductionTopics(AppDbContext db, int? mainTopicId, int? subTopicId)
        {
            _loadingTopics = true;

            try
            {
                LoadMainTopics(db, mainTopicId);

                if (mainTopicId.HasValue)
                {
                    LoadSubTopics(
                        db,
                        mainTopicId.Value,
                        subTopicId);
                }
                else
                {
                    cmbSubTopic.DataSource = null;
                    cmbSubTopic.SelectedIndex = -1;
                }
            }
            finally
            {
                _loadingTopics = false;
            }
        }

        // استایل فرم
        private void ApplyStyle()
        {
            lblContentInfo.Font = FontManager.Light();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            lblEditTitle.ApplaylblTitleStyle2();
            productionPanel.ApplaypnlPageContentStyle();
            lblContent.ApplaylblAddEditStyle();
            lblProductionTitle.ApplaylblAddEditStyle();
            lblProducer.ApplaylblAddEditStyle();
            lblDeliveryDate.ApplaylblAddEditStyle();
            lblDescription.ApplaylblAddEditStyle();
            lblProductionFormat.ApplaylblAddEditStyle();
            lblBranch.ApplaylblAddEditStyle();
            lblMainTopic.ApplaylblAddEditStyle();
            lblSubTopic.ApplaylblAddEditStyle();
            lblProductionDate.ApplaylblAddEditStyle();
            lblSeconds.ApplaylblAddEditStyle();
            lblMinutes.ApplaylblAddEditStyle();
            lblCount.ApplaylblAddEditStyle();
            lblLogoFile.ApplaylblAddEditStyle();
            lblNotes.ApplaylblAddEditStyle();
            lblStoragePath.ApplaylblAddEditStyle();
            btnBrowseStorage.ApplayOpenFolderButtonStyle2();
            dtpDeliveryDate.ApplaydatetpStyle();
            dtpProductionDate.ApplaydatetpStyle();
            lblProductionCode.Font = FontManager.Normal();
            lblCollection.ApplaylblAddEditStyle();
            btnNewCollection.ApplayAddButtonOnlyStyle();

        }
    }
}


