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
    public partial class TopicEditPage : UserControl
    {
        private readonly bool _isSubTopic;
        private readonly int? _topicId;
        private int? _loadedMainTopicId;

        public event EventHandler? SaveCompleted;
        public event EventHandler? CancelRequested;

        public TopicEditPage(
            bool isSubTopic,
            int? topicId = null,
            int? mainTopicId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            lblEditTitle.ApplaylblTitleStyle2();
            topicInfoPanel.ApplaypnlPageContentStyle();
            lblTopicTitle.ApplaylblAddEditStyle();
            lblMainTopic.ApplaylblAddEditStyle();
            btnSaveTopic.ApplayAddButtonOnlyStyle();

            _isSubTopic = isSubTopic;
            _topicId = topicId;

            btnSaveTopic.Click += btnSaveTopic_Click;
            btnCancelTopic.Click += btnCancelTopic_Click;

            // هنگام افزودن، موضوع به‌صورت پیش‌فرض فعال است.
            // CheckBox فقط هنگام ویرایش نمایش داده می‌شود.
            chkIsActive.Visible = _topicId.HasValue;
            chkIsActive.Checked = true;

            lblMainTopic.Visible = _isSubTopic;
            cmbMainTopic.Visible = _isSubTopic;

            if (_isSubTopic)
            {
                lblEditTitle.Text = _topicId.HasValue
                    ? "ویرایش موضوع فرعی"
                    : "افزودن موضوع فرعی";
                lblEditTitle.ApplaylblTitleStyle2();

                if (_topicId.HasValue)
                {
                    LoadSubTopic();

                    if (!btnSaveTopic.Enabled)
                        return;
                }

                LoadMainTopicsForCombo();

                if (_topicId.HasValue && _loadedMainTopicId.HasValue)
                {
                    cmbMainTopic.SelectedValue = _loadedMainTopicId.Value;
                }
                else if (mainTopicId.HasValue)
                {
                    cmbMainTopic.SelectedValue = mainTopicId.Value;
                }
            }
            else
            {
                lblEditTitle.Text = _topicId.HasValue
                    ? "ویرایش موضوع اصلی"
                    : "افزودن موضوع اصلی";
                lblEditTitle.ApplaylblTitleStyle2();

                if (_topicId.HasValue)
                    LoadMainTopic();
            }
        }

        // دریافت موضوعات اصلی برای ComboBox
        private void LoadMainTopicsForCombo()
        {
            try
            {
                using var db = new AppDbContext();

                var query = db.MainTopics.AsQueryable();

                // موضوعات فعال نمایش داده می‌شوند.
                // موضوع اصلی فعلی نیز حتی اگر غیرفعال باشد، در حالت ویرایش باقی می‌ماند.
                if (_topicId.HasValue && _loadedMainTopicId.HasValue)
                {
                    int currentMainTopicId = _loadedMainTopicId.Value;

                    query = query.Where(x =>
                        x.IsActive || x.Id == currentMainTopicId);
                }
                else
                {
                    query = query.Where(x => x.IsActive);
                }

                var topics = query
                    .OrderBy(x => x.Title)
                    .Select(x => new
                    {
                        x.Id,
                        x.Title
                    })
                    .ToList();

                cmbMainTopic.DataSource = topics;
                cmbMainTopic.DisplayMember = "Title";
                cmbMainTopic.ValueMember = "Id";
                cmbMainTopic.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت موضوعات اصلی:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveTopic.Enabled = false;
            }
        }

        // دریافت اطلاعات موضوع اصلی برای ویرایش
        private void LoadMainTopic()
        {
            try
            {
                using var db = new AppDbContext();

                var topic = db.MainTopics
                    .FirstOrDefault(x => x.Id == _topicId!.Value);

                if (topic == null)
                {
                    MessageBox.Show("موضوع اصلی موردنظر پیدا نشد.");
                    btnSaveTopic.Enabled = false;
                    return;
                }

                txtTopicTitle.Text = topic.Title;
                chkIsActive.Checked = topic.IsActive;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت موضوع اصلی:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveTopic.Enabled = false;
            }
        }

        // دریافت اطلاعات موضوع فرعی برای ویرایش
        private void LoadSubTopic()
        {
            try
            {
                using var db = new AppDbContext();

                var topic = db.SubTopics
                    .FirstOrDefault(x => x.Id == _topicId!.Value);

                if (topic == null)
                {
                    MessageBox.Show("موضوع فرعی موردنظر پیدا نشد.");
                    btnSaveTopic.Enabled = false;
                    return;
                }

                txtTopicTitle.Text = topic.Title;
                chkIsActive.Checked = topic.IsActive;

                _loadedMainTopicId = topic.MainTopicId;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت موضوع فرعی:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveTopic.Enabled = false;
            }
        }

        private void btnSaveTopic_Click(object? sender, EventArgs e)
        {
            string title = txtTopicTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("عنوان موضوع را وارد کن.");
                txtTopicTitle.Focus();
                return;
            }

            try
            {
                using var db = new AppDbContext();

                if (_isSubTopic)
                {
                    SaveSubTopic(db, title);
                }
                else
                {
                    SaveMainTopic(db, title);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره موضوع:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ذخیره موضوع اصلی
        private void SaveMainTopic(AppDbContext db, string title)
        {
            bool duplicateExists = db.MainTopics.Any(x =>
                x.Title.ToLower() == title.ToLower()
                && (!_topicId.HasValue || x.Id != _topicId.Value));

            if (duplicateExists)
            {
                MessageBox.Show(
                    "این موضوع اصلی قبلاً ثبت شده است.",
                    "عنوان تکراری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTopicTitle.Focus();
                txtTopicTitle.SelectAll();
                return;
            }

            bool isNew = !_topicId.HasValue;

            using var transaction = db.Database.BeginTransaction();

            MainTopic topic;

            if (_topicId.HasValue)
            {
                topic = db.MainTopics
                    .FirstOrDefault(x => x.Id == _topicId.Value)!;

                if (topic == null)
                {
                    MessageBox.Show("موضوع اصلی موردنظر پیدا نشد.");
                    return;
                }

                bool wasActive = topic.IsActive;

                topic.Title = title;
                topic.IsActive = chkIsActive.Checked;

                // اگر موضوع اصلی غیرفعال شد،
                // تمام زیرموضوع‌های فعال آن نیز غیرفعال می‌شوند.
                if (wasActive && !topic.IsActive)
                {
                    var activeSubTopics = db.SubTopics
                        .Where(x =>
                            x.MainTopicId == topic.Id &&
                            x.IsActive)
                        .ToList();

                    foreach (var subTopic in activeSubTopics)
                    {
                        subTopic.IsActive = false;
                    }
                }
            }
            else
            {
                topic = new MainTopic
                {
                    Title = title,
                    IsActive = true
                };

                db.MainTopics.Add(topic);
            }

            db.SaveChanges();

            ActivityLogService.Log(
                db,
                ActivityEntityTypes.MainTopic,
                topic.Id,
                isNew,
                $"موضوع اصلی «{topic.Title}»");

            transaction.Commit();

            SaveCompleted?.Invoke(this, EventArgs.Empty);
        }

        // ذخیره موضوع فرعی
        private void SaveSubTopic(AppDbContext db, string title)
        {
            if (cmbMainTopic.SelectedValue == null)
            {
                MessageBox.Show("موضوع اصلی را انتخاب کن.");
                cmbMainTopic.Focus();
                return;
            }

            int mainTopicId =
                Convert.ToInt32(cmbMainTopic.SelectedValue);

            var mainTopic = db.MainTopics
                .FirstOrDefault(x => x.Id == mainTopicId);

            if (mainTopic == null)
            {
                MessageBox.Show("موضوع اصلی انتخاب‌شده پیدا نشد.");
                return;
            }

            // اگر موضوع اصلی غیرفعال است، فقط اجازه ذخیره
            // موضوع فرعی غیرفعال و بدون تغییر والد را می‌دهیم.
            bool isCurrentParent =
                _topicId.HasValue &&
                _loadedMainTopicId.HasValue &&
                _loadedMainTopicId.Value == mainTopicId;

            if (!mainTopic.IsActive &&
                (!isCurrentParent || chkIsActive.Checked))
            {
                MessageBox.Show(
                    "موضوع اصلی انتخاب‌شده غیرفعال است. برای فعال کردن یا انتقال موضوع فرعی، ابتدا موضوع اصلی را فعال کن.",
                    "انتخاب نامعتبر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbMainTopic.Focus();
                return;
            }

            bool duplicateExists = db.SubTopics.Any(x =>
                x.MainTopicId == mainTopicId &&
                x.Title.ToLower() == title.ToLower() &&
                (!_topicId.HasValue || x.Id != _topicId.Value));

            if (duplicateExists)
            {
                MessageBox.Show(
                    "این موضوع فرعی قبلاً برای موضوع اصلی انتخاب‌شده ثبت شده است.",
                    "عنوان تکراری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTopicTitle.Focus();
                txtTopicTitle.SelectAll();
                return;
            }

            bool isNew = !_topicId.HasValue;

            using var transaction = db.Database.BeginTransaction();

            SubTopic topic;

            if (_topicId.HasValue)
            {
                topic = db.SubTopics
                    .FirstOrDefault(x => x.Id == _topicId.Value)!;

                if (topic == null)
                {
                    MessageBox.Show("موضوع فرعی موردنظر پیدا نشد.");
                    return;
                }

                topic.Title = title;
                topic.MainTopicId = mainTopicId;
                topic.IsActive = chkIsActive.Checked;
            }
            else
            {
                topic = new SubTopic
                {
                    Title = title,
                    MainTopicId = mainTopicId,
                    IsActive = true
                };

                db.SubTopics.Add(topic);
            }

            db.SaveChanges();

            ActivityLogService.Log(
                db,
                ActivityEntityTypes.SubTopic,
                topic.Id,
                isNew,
                $"زیرموضوع «{topic.Title}» از موضوع «{mainTopic.Title}»");

            transaction.Commit();

            SaveCompleted?.Invoke(this, EventArgs.Empty);
        }
        private void btnCancelTopic_Click(object? sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpTopic.SuspendLayout();
            tlpTopic.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpTopic.ColumnCount = 3;
                tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                tlpTopic.ColumnCount = 2;
                tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlpTopic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            tlpTopic.ResumeLayout(true);
        }

        private void TopicEditPage_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
