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
using Microsoft.EntityFrameworkCore;
using Chanel_Reports.Services;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Fonts;

namespace Chanel_Reports.Forms.Pages
{
    public partial class PublicationEditPage : UserControl
    {
        public event EventHandler? CancelRequested;
        public event EventHandler? SaveCompleted;

        private readonly int? _publicationId;

        private ComboBoxLiveSearch<ProductionOption>? _productionSearch;

        public PublicationEditPage(int? publicationId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            lblEditTitle.ApplaylblTitleStyle2();
            pnlcontentpublication.ApplaypnlPageContentStyle();
            lblSourceType.ApplaylblAddEditStyle();
            lblAcquiredTitle.ApplaylblAddEditStyle();
            lblMainTopic.ApplaylblAddEditStyle();
            lblSubTopic.ApplaylblAddEditStyle();
            lblProductionFormat.ApplaylblAddEditStyle();
            lblAcquiredMinutes.ApplaylblAddEditStyle();
            lblAcquiredSeconds.ApplaylblAddEditStyle();
            lblAcquiredCount.ApplaylblAddEditStyle();
            lblPublicationTitle.ApplaylblAddEditStyle();
            lblPublicationDate.ApplaylblAddEditStyle();
            lblPublicationLink.ApplaylblAddEditStyle();
            lblPublicationDescription.ApplaylblAddEditStyle();
            lblProduction.ApplaylblAddEditStyle();
            lblOwnTitle.ApplaylblAddEditStyle();
            lblOwnMainTopic.ApplaylblAddEditStyle();
            lblOwnSubTopic.ApplaylblAddEditStyle();
            lblOwnFormat.ApplaylblAddEditStyle();
            lblOwnQuantity.ApplaylblAddEditStyle();
            btnSavePublication.ApplayAddButtonOnlyStyle();
            dtpPublicationDate.ApplaydatetpStyle();

            _publicationId = publicationId;

            btnCancelPublication.Click += (s, e) =>
                CancelRequested?.Invoke(this, EventArgs.Empty);

            btnSavePublication.Click += btnSavePublication_Click;

            rdoOwnProduction.CheckedChanged += (s, e) =>
            {
                if (rdoOwnProduction.Checked)
                    SetSourceMode();
            };

            rdoAcquired.CheckedChanged += (s, e) =>
            {
                if (rdoAcquired.Checked)
                    SetSourceMode();
            };

            cmbProduction.SelectedIndexChanged += cmbProduction_SelectedIndexChanged;
            cmbMainTopic.SelectedIndexChanged += cmbMainTopic_SelectedIndexChanged;

            cmbMainTopic.SelectionChangeCommitted += cmbMainTopic_SelectionChangeCommitted;
            cmbSubTopic.SelectionChangeCommitted += cmbSubTopic_SelectionChangeCommitted;

            cmbProductionFormat.SelectedIndexChanged += cmbProductionFormat_SelectedIndexChanged;

            LoadLookupData();
            LoadProductions();

            SetSourceMode();

            if (_publicationId.HasValue)
                LoadPublicationData(_publicationId.Value);
        }

        // -----------------------------
        // بارگذاری اطلاعات پایه
        // -----------------------------

        private void LoadLookupData()
        {
            try
            {
                using var db = new AppDbContext();

                cmbMainTopic.DataSource = db.MainTopics
                    .AsNoTracking()
                    .OrderBy(x => x.Title)
                    .Select(x => new LookupOption
                    {
                        Id = x.Id,
                        Title = x.Title,
                        IsActive = x.IsActive
                    })
                    .ToList();

                cmbMainTopic.DisplayMember = nameof(LookupOption.Title);
                cmbMainTopic.ValueMember = nameof(LookupOption.Id);
                cmbMainTopic.SelectedIndex = -1;

                cmbProductionFormat.DataSource = db.ProductionFormats
                    .AsNoTracking()
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Title)
                    .Select(x => new LookupOption
                    {
                        Id = x.Id,
                        Title = x.Title,
                        QuantityUnit = x.QuantityUnit
                    })
                    .ToList();

                cmbProductionFormat.DisplayMember = nameof(LookupOption.Title);
                cmbProductionFormat.ValueMember = nameof(LookupOption.Id);
                cmbProductionFormat.SelectedIndex = -1;

                cmbSubTopic.DataSource = null;
                cmbSubTopic.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری موضوعات و قالب‌ها:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadProductions()
        {
            try
            {
                using var db = new AppDbContext();

                var productions = db.Productions
                    .AsNoTracking()
                    .Include(x => x.Content)
                    .OrderByDescending(x => x.ProductionDate)
                    .ToList()
                    .Select(x => new ProductionOption
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Title = x.Title,
                        ContentTitle = x.Content?.Title ?? "مستقل از محتوا",
                        DisplayTitle = $"{x.Title} - {x.Content?.Title ?? "مستقل از محتوا"}"
                    })
                    .ToList();

                _productionSearch ??=
                    new ComboBoxLiveSearch<ProductionOption>(
                        cmbProduction,
                        nameof(ProductionOption.DisplayTitle),
                        nameof(ProductionOption.Id),
                        x => $"{x.Id} {x.Code} {x.Title} {x.ContentTitle}");

                _productionSearch.SetItems(productions);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری تولیدات:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // -----------------------------
        // تغییر نوع منبع
        // -----------------------------

        private void SetSourceMode()
        {
            bool isOwnProduction = rdoOwnProduction.Checked;

            pnlownProductionPanel.Visible = isOwnProduction;
            pnlacquiredWorkPanel.Visible = !isOwnProduction;

            if (isOwnProduction)
            {
                LoadSelectedProductionInfo();
            }
            else
            {
                UpdateAcquiredQuantityPanels();
            }
        }

        // -----------------------------
        // اطلاعات تولید انتخاب‌شده
        // -----------------------------

        private void cmbProduction_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_productionSearch?.IsUpdating == true)
                return;

            LoadSelectedProductionInfo();
        }

        private void LoadSelectedProductionInfo()
        {
            if (_productionSearch?.IsUpdating == true)
                return;

            txtOwnTitle.Clear();
            txtOwnMainTopic.Clear();
            txtOwnSubTopic.Clear();
            txtOwnFormat.Clear();
            txtOwnQuantity.Clear();

            if (cmbProduction.SelectedValue == null)
                return;

            if (!int.TryParse(
                cmbProduction.SelectedValue.ToString(),
                out int productionId))
                return;

            try
            {
                using var db = new AppDbContext();

                var production = db.Productions
                    .AsNoTracking()
                    .Include(x => x.MainTopic)
                    .Include(x => x.SubTopic)
                    .Include(x => x.ProductionFormat)
                    .FirstOrDefault(x => x.Id == productionId);

                if (production == null)
                    return;

                txtOwnTitle.Text = production.Title;

                txtOwnMainTopic.Text = production.MainTopic?.Title ?? "";
                txtOwnSubTopic.Text = production.SubTopic?.Title ?? "";

                txtOwnFormat.Text = production.ProductionFormat.Title;

                if (string.Equals(production.ProductionFormat.QuantityUnit, "Minute", StringComparison.OrdinalIgnoreCase))
                {
                    int totalSeconds = decimal.ToInt32(
                        Math.Round(
                            production.Quantity,
                            0,
                            MidpointRounding.AwayFromZero));

                    int minutes = totalSeconds / 60;
                    int seconds = totalSeconds % 60;

                    txtOwnQuantity.Text =
                        $"{minutes} دقیقه و {seconds} ثانیه";
                }
                else if (string.Equals(
                    production.ProductionFormat.QuantityUnit,
                    "Count",
                    StringComparison.OrdinalIgnoreCase))
                {
                    txtOwnQuantity.Text =
                        $"{production.Quantity:N0} عدد";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری مشخصات تولید:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // -----------------------------
        // بارگذاری موضوعات فرعی
        // -----------------------------

        private void cmbMainTopic_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSubTopics();
        }

        private void LoadSubTopics()
        {
            cmbSubTopic.DataSource = null;
            cmbSubTopic.SelectedIndex = -1;

            if (cmbMainTopic.SelectedValue == null)
                return;

            if (!int.TryParse(
                cmbMainTopic.SelectedValue.ToString(),
                out int mainTopicId))
                return;

            try
            {
                using var db = new AppDbContext();

                var subTopics = db.SubTopics
                    .AsNoTracking()
                    .Where(x => x.MainTopicId == mainTopicId)
                    .OrderBy(x => x.Title)
                    .Select(x => new LookupOption
                    {
                        Id = x.Id,
                        Title = x.Title,
                        IsActive = x.IsActive
                    })
                    .ToList();

                cmbSubTopic.DataSource = subTopics;
                cmbSubTopic.DisplayMember = nameof(LookupOption.Title);
                cmbSubTopic.ValueMember = nameof(LookupOption.Id);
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
        // -----------------------------
        // بارگذاری اطلاعات برای ویرایش
        // -----------------------------

        private void LoadPublicationData(int publicationId)
        {
            try
            {
                using var db = new AppDbContext();

                var publication = db.Publications
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == publicationId);

                if (publication == null)
                {
                    MessageBox.Show(
                        "اطلاعات انتشار پیدا نشد.",
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    CancelRequested?.Invoke(this, EventArgs.Empty);
                    return;
                }

                dtpPublicationDate.Value =
                    publication.PublicationDate.ToDateTime(
                        TimeOnly.MinValue);

                txtPublicationTitle.Text = publication.Title;
                txtPublicationLink.Text = publication.Link;
                txtPublicationDescription.Text =
                    publication.Description;

                if (publication.ProductionId.HasValue)
                {
                    rdoOwnProduction.Checked = true;

                    cmbProduction.SelectedValue =
                        publication.ProductionId.Value;
                }
                else
                {
                    rdoAcquired.Checked = true;

                    if (publication.MainTopicId.HasValue)
                    {
                        cmbMainTopic.SelectedValue = publication.MainTopicId.Value;
                    }

                    if (publication.SubTopicId.HasValue)
                    {
                        cmbSubTopic.SelectedValue = publication.SubTopicId.Value;
                    }

                    if (publication.ProductionFormatId.HasValue)
                    {
                        cmbProductionFormat.SelectedValue = publication.ProductionFormatId.Value;
                    }
                    LoadAcquiredQuantity(publication.Quantity);
                }

                SetSourceMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری اطلاعات انتشار:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // -----------------------------
        // اعتبارسنجی فرم
        // -----------------------------

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtPublicationTitle.Text))
            {
                MessageBox.Show("عنوان انتشار را وارد کنید.");
                txtPublicationTitle.Focus();
                return false;
            }

            if (txtPublicationTitle.Text.Trim().Length > 300)
            {
                MessageBox.Show("عنوان انتشار نباید بیشتر از ۳۰۰ کاراکتر باشد.");
                return false;
            }

            if (txtPublicationLink.Text.Trim().Length > 2000)
            {
                MessageBox.Show("لینک نباید بیشتر از ۲۰۰۰ کاراکتر باشد.");
                return false;
            }

            if (txtPublicationDescription.Text.Length > 2000)
            {
                MessageBox.Show("شرح انتشار نباید بیشتر از ۲۰۰۰ کاراکتر باشد.");
                return false;
            }

            if (rdoOwnProduction.Checked)
            {
                if (!TryGetSelectedId(cmbProduction, out _))
                {
                    MessageBox.Show("یک تولید را انتخاب کنید.");
                    cmbProduction.Focus();
                    return false;
                }
            }
            else
            {
                if (!TryGetSelectedId(cmbMainTopic, out _))
                {
                    MessageBox.Show("موضوع اصلی را انتخاب کنید.");
                    cmbMainTopic.Focus();
                    return false;
                }

                if (!TryGetSelectedId(cmbProductionFormat, out _))
                {
                    MessageBox.Show("قالب اثر را انتخاب کنید.");
                    cmbProductionFormat.Focus();
                    return false;
                }

                if (cmbProductionFormat.SelectedItem is not LookupOption format)
                {
                    MessageBox.Show("قالب اثر معتبر نیست.");
                    cmbProductionFormat.Focus();
                    return false;
                }

                if (string.Equals(
                    format.QuantityUnit,
                    "Minute",
                    StringComparison.OrdinalIgnoreCase))
                {
                    if (nudAcquiredMinutes.Value == 0 &&
                        nudAcquiredSeconds.Value == 0)
                    {
                        MessageBox.Show("مدت اثر را وارد کنید.");
                        nudAcquiredMinutes.Focus();
                        return false;
                    }
                }
                else if (string.Equals(format.QuantityUnit, "Count", StringComparison.OrdinalIgnoreCase))
                {
                    if (nudAcquiredCount.Value <= 0)
                    {
                        MessageBox.Show("تعداد اثر را وارد کنید.");
                        nudAcquiredCount.Focus();
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("واحد مقدار قالب اثر تعریف نشده است.");
                    cmbProductionFormat.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool TryGetSelectedId(ComboBox comboBox, out int id)
        {
            id = 0;

            return comboBox.SelectedValue != null &&
                   int.TryParse(
                       comboBox.SelectedValue.ToString(),
                       out id) &&
                   id > 0;
        }

        // -----------------------------
        // ذخیره و ویرایش انتشار
        // -----------------------------

        private void btnSavePublication_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                bool isNew = !_publicationId.HasValue;

                Publication publication;

                if (_publicationId.HasValue)
                {
                    var existingPublication = db.Publications
                        .FirstOrDefault(x => x.Id == _publicationId.Value);

                    if (existingPublication == null)
                    {
                        MessageBox.Show(
                            "انتشار موردنظر پیدا نشد.",
                            "خطا",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    publication = existingPublication;
                }
                else
                {
                    // دریافت تنظیمات شماره‌گذاری
                    var settings = db.AppSettings
                        .FirstOrDefault(x => x.Id == 1);

                    if (settings == null)
                    {
                        MessageBox.Show("تنظیمات شماره‌گذاری انتشار پیدا نشد.");
                        return;
                    }

                    // تولید کد انتشار با پیش‌کد 30
                    publication = new Publication
                    {
                        Code = "30" + settings.NextPublicationNumber
                            .ToString(System.Globalization.CultureInfo.InvariantCulture)
                    };

                    // افزایش شمارنده برای انتشار بعدی
                    settings.NextPublicationNumber++;

                    db.Publications.Add(publication);
                }

                publication.PublicationDate =
                    DateOnly.FromDateTime(dtpPublicationDate.Value);

                publication.Title =
                    txtPublicationTitle.Text.Trim();

                publication.Link =
                    txtPublicationLink.Text.Trim();

                publication.Description =
                    txtPublicationDescription.Text.Trim();

                if (rdoOwnProduction.Checked)
                {
                    TryGetSelectedId(
                        cmbProduction,
                        out int productionId);

                    publication.ProductionId = productionId;

                    publication.MainTopicId = null;
                    publication.SubTopicId = null;
                    publication.ProductionFormatId = null;

                    // مقدار تولید خودمان از جدول Production خوانده می‌شود.
                    publication.Quantity = null;
                }
                else
                {
                    TryGetSelectedId(
                        cmbMainTopic,
                        out int mainTopicId);

                    TryGetSelectedId(
                        cmbProductionFormat,
                        out int formatId);

                    publication.ProductionId = null;
                    publication.MainTopicId = mainTopicId;
                    publication.ProductionFormatId = formatId;

                    publication.SubTopicId =
                        TryGetSelectedId(
                            cmbSubTopic,
                            out int subTopicId)
                            ? subTopicId
                            : null;

                    // ذخیره تعداد یا مدت اثر تأمینی
                    publication.Quantity = GetAcquiredQuantity();
                }

                db.SaveChanges();

                ActivityLogService.Log(db, ActivityEntityTypes.Publication, publication.Id, isNew, $"انتشار «{publication.Title}»");

                transaction.Commit();

                SaveCompleted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره اطلاعات انتشار:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        // -----------------------------
        // کلاس‌های گزینه‌های ComboBox
        // -----------------------------

        private class LookupOption
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public bool IsActive { get; set; }

            public string QuantityUnit { get; set; } = string.Empty;
        }

        private class ProductionOption
        {
            public int Id { get; set; }

            public string Code { get; set; } = string.Empty;

            public string Title { get; set; } = string.Empty;

            public string ContentTitle { get; set; } = string.Empty;

            public string DisplayTitle { get; set; } = string.Empty;
        }

        // هشدار غیرفعال بودن موضوع اصلی

        private void cmbMainTopic_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (!rdoAcquired.Checked)
                return;

            if (cmbMainTopic.SelectedItem is LookupOption topic &&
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
            if (!rdoAcquired.Checked)
                return;

            if (cmbSubTopic.SelectedItem is LookupOption topic &&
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

        private void cmbProductionFormat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateAcquiredQuantityPanels();
        }

        private void UpdateAcquiredQuantityPanels()
        {
            if (!rdoAcquired.Checked ||
                cmbProductionFormat.SelectedItem is not LookupOption format)
            {
                pnlAcquiredDuration.Visible = false;
                pnlAcquiredCount.Visible = false;
                return;
            }

            bool isDuration = string.Equals(
                format.QuantityUnit,
                "Minute",
                StringComparison.OrdinalIgnoreCase);

            bool isCount = string.Equals(
                format.QuantityUnit,
                "Count",
                StringComparison.OrdinalIgnoreCase);

            pnlAcquiredDuration.Visible = isDuration;
            pnlAcquiredCount.Visible = isCount;

            if (isDuration)
                pnlAcquiredDuration.BringToFront();
            else if (isCount)
                pnlAcquiredCount.BringToFront();
        }

        // خواندن مقدار برای ویرایش
        private void LoadAcquiredQuantity(decimal? quantity)
        {
            nudAcquiredMinutes.Value = 0;
            nudAcquiredSeconds.Value = 0;
            nudAcquiredCount.Value = 0;

            if (cmbProductionFormat.SelectedItem is not LookupOption format ||
                !quantity.HasValue)
                return;

            if (string.Equals(
                format.QuantityUnit,
                "Minute",
                StringComparison.OrdinalIgnoreCase))
            {
                int totalSeconds = decimal.ToInt32(
                    Math.Round(
                        quantity.Value,
                        0,
                        MidpointRounding.AwayFromZero));

                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;

                nudAcquiredMinutes.Value = Math.Min(
                    minutes,
                    (int)nudAcquiredMinutes.Maximum);

                nudAcquiredSeconds.Value = seconds;
            }
            else if (string.Equals(
                format.QuantityUnit,
                "Count",
                StringComparison.OrdinalIgnoreCase))
            {
                nudAcquiredCount.Value = Math.Min(
                    quantity.Value,
                    nudAcquiredCount.Maximum);
            }
        }

        // دریافت مقدار برای ذخیره
        private decimal GetAcquiredQuantity()
        {
            if (cmbProductionFormat.SelectedItem is not LookupOption format)
                throw new InvalidOperationException(
                    "قالب اثر را انتخاب کنید.");

            if (string.Equals(
                format.QuantityUnit,
                "Minute",
                StringComparison.OrdinalIgnoreCase))
            {
                return (nudAcquiredMinutes.Value * 60)
                       + nudAcquiredSeconds.Value;
            }

            if (string.Equals(
                format.QuantityUnit,
                "Count",
                StringComparison.OrdinalIgnoreCase))
            {
                return nudAcquiredCount.Value;
            }

            throw new InvalidOperationException(
                "واحد مقدار قالب اثر معتبر نیست.");
        }

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpPublicationInfo.SuspendLayout();
            tlpPublicationInfo.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpPublicationInfo.ColumnCount = 4;
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            else
            {
                tlpPublicationInfo.ColumnCount = 3;
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                tlpPublicationInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }
            tlpPublicationInfo.ResumeLayout(true);
        }

        private void PublicationEditPage_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
