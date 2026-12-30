using Chanel_Reports.Data;
using Chanel_Reports.Forms;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Windows;
using System.Windows.Interop;

namespace Chanel_Reports
{
    public partial class MainWindow : Window
    {
        private readonly CultureInfo _persianCulture = CultureInfo.GetCultureInfo("fa-IR");
        private MainForm? _legacyWindow;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            TxtGreeting.Text = DateTime.Now.ToString(
                "dddd، dd MMMM yyyy",
                _persianCulture);

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                using var db = new AppDbContext();

                int contentsCount = db.Contents.Count();
                int completedCount = db.Productions.Count(x => x.ProductionDate != null);
                int inProgressCount = db.Productions.Count(x => x.ProductionDate == null);
                int publicationsCount = db.Publications.Count();
                int unpublishedCount = db.Productions.Count(x =>
                    x.ProductionDate != null &&
                    !db.Publications.Any(publication => publication.ProductionId == x.Id));

                TxtContentsCount.Text = FormatNumber(contentsCount);
                TxtCompletedCount.Text = FormatNumber(completedCount);
                TxtInProgressCount.Text = FormatNumber(inProgressCount);
                TxtPublicationsCount.Text = FormatNumber(publicationsCount);
                TxtUnpublishedCount.Text = FormatNumber(unpublishedCount);

                var activities = db.ActivityLogs
                    .AsNoTracking()
                    .OrderByDescending(x => x.ActivityDate)
                    .ThenByDescending(x => x.Id)
                    .Take(8)
                    .Select(x => new
                    {
                        x.Description,
                        x.ActionType,
                        x.ActivityDate
                    })
                    .ToList()
                    .Select(x => new ActivityEntry(
                        x.Description,
                        GetActionText(x.ActionType),
                        x.ActivityDate.ToString("yyyy/MM/dd  HH:mm", _persianCulture)))
                    .ToList();

                RecentActivities.ItemsSource = activities;
                TxtNoActivities.Visibility = activities.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                TxtDashboardStatus.Text = string.Empty;
            }
            catch (Exception ex)
            {
                TxtDashboardStatus.Text =
                    "بارگذاری آمار داشبورد ناموفق بود: " + ex.Message;
            }
        }

        private string FormatNumber(int value) =>
            value.ToString("N0", _persianCulture);

        private static string GetActionText(string actionType) =>
            actionType switch
            {
                "Create" => "ایجاد شد",
                "Update" => "ویرایش شد",
                _ => "ثبت شد"
            };

        private void OpenLegacyApp_Click(object sender, RoutedEventArgs e)
        {
            if (_legacyWindow is { IsDisposed: false })
            {
                _legacyWindow.Activate();
                _legacyWindow.BringToFront();
                return;
            }

            _legacyWindow = new MainForm
            {
                StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            };
            _legacyWindow.FormClosed += (_, _) => _legacyWindow = null;
            _legacyWindow.Show(new WpfWindowOwner(this));
        }

        private sealed record ActivityEntry(
            string Description,
            string Action,
            string DateText);

        private sealed class WpfWindowOwner : System.Windows.Forms.IWin32Window
        {
            public WpfWindowOwner(Window window)
            {
                Handle = new WindowInteropHelper(window).Handle;
            }

            public IntPtr Handle { get; }
        }
    }
}
