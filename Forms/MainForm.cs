using Chanel_Reports.Data;
using Chanel_Reports.Fonts;
using Chanel_Reports.Forms.Pages;
using Chanel_Reports.Services;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chanel_Reports.Forms
{
    public partial class MainForm : Form
    {
        private readonly DashboardPage _dashboardPage;
        private ContentsPage? _contentsPage;
        private ContentProducersPage? _contentProducersPage;
        private ProducersPage? _producersPage;
        private TopicsPage? _topicsPage;
        private ProductionsPage? _productionsPage;
        private SettingsPage? _settingsPage;
        private ProductionFormatsPage? _productionFormatsPage;
        private PublicationsPage? _publicationsPage;
        private ReportsPage? _reportsPage;
        private BranchesPage? _branchesPage;

        public MainForm()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            lblBrandTitle.Font = FontManager.Medium(18);
            lblTitle.Font = FontManager.Medium(14);

            _dashboardPage = new DashboardPage();
            btnDashboard.Click += (s, e) => ShowPage(_dashboardPage);
            btnContents.Click += (s, e) => OpenContentsPage();
            btnContentProducers.Click += (s, e) => OpenContentProducersPage();
            btnProducers.Click += (s, e) => OpenProducersPage();
            btnTopics.Click += (s, e) => OpenTopicsPage();
            btnProductions.Click += (s, e) => OpenProductionsPage();
            btnSettings.Click += (s, e) => OpenSettingsPage();
            btnPublications.Click += (s, e) => OpenPublicationsPage();
            lblAppVersion.Font = FontManager.Light(7);

            FormClosing += MainForm_FormClosing;

            ShowPage(_dashboardPage);

            Load += MainForm_Load;
        }

        private void OpenContentsPage()
        {
            if (_contentsPage == null)
            {
                _contentsPage = new ContentsPage();
                _contentsPage.AddContentRequested += (s, e) => OpenContentEditor(null);

                _contentsPage.EditContentRequested += id => OpenContentEditor(id);
            }

            _contentsPage.LoadContents();
            ShowPage(_contentsPage);
        }

        private void OpenProductionsPage()
        {
            if (_productionsPage == null)
            {
                _productionsPage = new ProductionsPage();
                _productionsPage.EditProductionRequested += OpenProductionEditor;
            }

            _productionsPage.LoadProductions();
            ShowPage(_productionsPage);
        }

        private void OpenContentEditor(int? contentId)
        {
            var page = new ContentEditPage(contentId);

            page.CancelRequested += (s, e) =>
                OpenContentsPage();

            page.SaveCompleted += (s, e) =>
            {
                OpenContentsPage();

                MessageBox.Show(
                    "اطلاعات محتوا با موفقیت ذخیره شد.",
                    "ذخیره اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(page);
        }

        private void OpenContentProducersPage()
        {
            if (_contentProducersPage == null)
            {
                _contentProducersPage = new ContentProducersPage();

                _contentProducersPage.EditProducerRequested +=
                    OpenContentProducerEditor;
            }

            _contentProducersPage.LoadProducers();

            ShowPage(_contentProducersPage);
        }

        private void OpenContentProducerEditor(int? producerId)
        {
            ContentProducerEditPage editPage =
                new ContentProducerEditPage(producerId);

            editPage.CancelRequested += (s, e) =>
            {
                if (_contentProducersPage != null)
                {
                    ShowPage(_contentProducersPage);
                }
            };

            editPage.SaveCompleted += (s, e) =>
            {
                if (_contentProducersPage != null)
                {
                    _contentProducersPage.LoadProducers();
                    ShowPage(_contentProducersPage);
                }

                MessageBox.Show(
                    "اطلاعات تهیه‌کننده با موفقیت ذخیره شد.",
                    "ذخیره اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(editPage);
        }

        private void OpenProducersPage()
        {
            if (_producersPage == null)
            {
                _producersPage = new ProducersPage();
                _producersPage.EditProducerRequested += OpenProducerEditor;
            }

            _producersPage.LoadProducers();
            ShowPage(_producersPage);
        }

        private void OpenProducerEditor(int? producerId)
        {
            ProducerEditPage editPage = new ProducerEditPage(producerId);

            editPage.CancelRequested += (s, e) =>
            {
                if (_producersPage != null)
                    ShowPage(_producersPage);
            };

            editPage.SaveCompleted += (s, e) =>
            {
                if (_producersPage != null)
                {
                    _producersPage.RefreshProducers();
                    ShowPage(_producersPage);
                }

                MessageBox.Show(
                    "اطلاعات تولیدکننده با موفقیت ذخیره شد.",
                    "ذخیره اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(editPage);
        }

        private void OpenTopicsPage()
        {
            if (_topicsPage == null)
            {
                _topicsPage = new TopicsPage();
                _topicsPage.EditTopicRequested += OpenTopicEditor;
            }

            _topicsPage.LoadTopics();
            ShowPage(_topicsPage);
        }

        private void OpenTopicEditor(bool isSubTopic, int? topicId, int? mainTopicId)
        {
            TopicEditPage editPage = new TopicEditPage(
                isSubTopic,
                topicId,
                mainTopicId);

            editPage.CancelRequested += (s, e) =>
            {
                if (_topicsPage != null)
                    ShowPage(_topicsPage);
            };

            editPage.SaveCompleted += (s, e) =>
            {
                if (_topicsPage != null)
                {
                    _topicsPage.LoadTopics();
                    ShowPage(_topicsPage);
                }

                MessageBox.Show(
                    "اطلاعات موضوع با موفقیت ذخیره شد.",
                    "ذخیره اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(editPage);
        }

        private void OpenProductionEditor(int? productionId)
        {
            ProductionEditPage editPage =
                new ProductionEditPage(productionId);

            editPage.CancelRequested += (s, e) =>
            {
                if (_productionsPage != null)
                    ShowPage(_productionsPage);
            };

            editPage.SaveCompleted += (s, e) =>
            {
                if (_productionsPage != null)
                {
                    _productionsPage.LoadProductions();
                    ShowPage(_productionsPage);
                }

                MessageBox.Show(
                    "اطلاعات تولید با موفقیت ذخیره شد.",
                    "ذخیره اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(editPage);
        }

        private void OpenSettingsPage()
        {
            if (_settingsPage == null)
            {
                _settingsPage = new SettingsPage();
                _settingsPage.OpenProductionFormatsRequested +=
                    OpenProductionFormatsPage;
                _settingsPage.BranchesRequested +=
                    (s, e) => OpenBranchesPage();
            }

            ShowPage(_settingsPage);
        }

        private void OpenProductionFormatsPage()
        {
            if (_productionFormatsPage == null)
            {
                _productionFormatsPage = new ProductionFormatsPage();
                _productionFormatsPage.EditFormatRequested +=
                    OpenProductionFormatEditor;
            }

            _productionFormatsPage.LoadFormats();
            ShowPage(_productionFormatsPage);
        }

        private void OpenProductionFormatEditor(int? formatId)
        {
            var page = new ProductionFormatEditPage(formatId);

            page.CancelRequested += (s, e) =>
                OpenProductionFormatsPage();

            page.SaveCompleted += (s, e) =>
            {
                OpenProductionFormatsPage();

                MessageBox.Show(
                    "قالب تولید با موفقیت ذخیره شد.",
                    "ذخیره اطلاعات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(page);
        }

        private void OpenPublicationsPage()
        {
            if (_publicationsPage == null)
            {
                _publicationsPage = new PublicationsPage();

                _publicationsPage.AddPublicationRequested +=
                    (s, e) => OpenPublicationEditor(null);

                _publicationsPage.EditPublicationRequested +=
                    id => OpenPublicationEditor(id);
            }

            _publicationsPage.LoadPublications();
            ShowPage(_publicationsPage);
        }

        private void OpenPublicationEditor(int? publicationId = null)
        {
            var page = new PublicationEditPage(publicationId);

            page.CancelRequested += (s, e) =>
            {
                OpenPublicationsPage();
            };

            page.SaveCompleted += (s, e) =>
            {
                OpenPublicationsPage();

                MessageBox.Show(
                    "اطلاعات انتشار با موفقیت ذخیره شد.",
                    "موفقیت",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(page);
        }

        private void OpenBranchesPage()
        {
            if (_branchesPage == null)
            {
                _branchesPage = new BranchesPage();

                _branchesPage.AddBranchRequested += (s, e) =>
                    OpenBranchEditor();

                _branchesPage.EditBranchRequested += id =>
                    OpenBranchEditor(id);
            }

            _branchesPage.LoadBranches();
            ShowPage(_branchesPage);
        }

        private void OpenBranchEditor(int? branchId = null)
        {
            var page = new BranchEditPage(branchId);

            page.CancelRequested += (s, e) =>
                OpenBranchesPage();

            page.SaveCompleted += (s, e) =>
            {
                OpenBranchesPage();

                MessageBox.Show(
                    "اطلاعات شعبه با موفقیت ذخیره شد.",
                    "موفقیت",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ShowPage(page);
        }

        private void ShowPage(UserControl page)
        {
            contentPanel.SuspendLayout();
            contentPanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            contentPanel.ResumeLayout();

            // به‌روزرسانی اطلاعات داشبورد هنگام نمایش
            if (ReferenceEquals(page, _dashboardPage))
            {
                _dashboardPage.LoadDashboardData();
            }
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            Version? version = Assembly.GetExecutingAssembly().GetName().Version;

            lblAppVersion.Text = $"نسخه {version?.Major}.{version?.Minor}.{version?.Build}";

            try
            {
                int pendingCount =
                    FolderTransferService.GetPendingTransferCount();

                if (pendingCount == 0)
                    return;

                var result = MessageBox.Show(
                    $"تعداد {pendingCount} انتقال پوشه ناتمام وجود دارد.\n\n" +
                    "آیا می‌خواهید عملیات انتقال ادامه پیدا کند؟",
                    "انتقال‌های ناتمام",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                int completedCount =
                    FolderTransferService.ResumePendingTransfers();

                int remainingCount =
                    FolderTransferService.GetPendingTransferCount();

                MessageBox.Show(
                    $"تعداد انتقال‌های تکمیل‌شده: {completedCount}\n" +
                    $"تعداد انتقال‌های باقی‌مانده: {remainingCount}",
                    "نتیجه بررسی انتقال‌ها",
                    MessageBoxButtons.OK,
                    remainingCount == 0
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "بررسی انتقال‌های ناتمام با خطا مواجه شد:\n\n" +
                    ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            _reportsPage ??= new ReportsPage();
            ShowPage(_reportsPage);
        }

        //پرسش پشتیبان‌گیری هنگام خروج
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            var answer = MessageBox.Show(
                "آیا پیش از خروج از برنامه، از اطلاعات پشتیبان‌گیری شود؟",
                "پشتیبان‌گیری هنگام خروج",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            // لغو خروج
            if (answer == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            // خروج بدون پشتیبان‌گیری
            if (answer == DialogResult.No)
                return;

            try
            {
                string backupFolder;

                using (var db = new AppDbContext())
                {
                    var settings = db.AppSettings
                        .AsNoTracking()
                        .FirstOrDefault(x => x.Id == 1);

                    backupFolder = settings?.BackupFolderPath ?? "";
                }

                if (string.IsNullOrWhiteSpace(backupFolder) ||
                    !Directory.Exists(backupFolder))
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        "مسیر پشتیبان‌گیری تنظیم نشده یا در دسترس نیست.\n" +
                        "ابتدا مسیر پشتیبان‌گیری را در تنظیمات مشخص کنید.",
                        "پشتیبان‌گیری",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string backupFile =
                    DatabaseBackupService.CreateBackup(backupFolder);

                MessageBox.Show(
                    "پشتیبان‌گیری با موفقیت انجام شد.",
                    "پشتیبان‌گیری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "پشتیبان‌گیری انجام نشد و خروج از برنامه لغو شد.\n\n" +
                    ex.Message,
                    "خطا در پشتیبان‌گیری",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
