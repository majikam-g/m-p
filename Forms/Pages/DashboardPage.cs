using Chanel_Reports.Data;
using Chanel_Reports.Class;
using Chanel_Reports.Class.Styles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chanel_Reports.Fonts;

namespace Chanel_Reports.Forms.Pages
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            pnlTitle.ApplaypnlTitlesStyle();
            lblPageTitle.ApplaylblTitleStyle();
            lblPageDescription.ApplaylblDescriptionTitleStyle();
            pnlDashbordContent.ApplaypnlPageContentStyle();

            lblContentsTitle.ApplaylblCardStyle();
            lblContentsCount.ApplaylblCardStyle();
            lblUnproducedcontent.ApplaylblCardStyle();
            lblUnproducedcontentCount.ApplaylblCardStyle();
            lblProductionsTitle.ApplaylblCardStyle();
            lblProductionsCount.ApplaylblCardStyle();
            lblInProgressTitle.ApplaylblCardStyle();
            lblInProgressCount.ApplaylblCardStyle();
            lblPublicationsTitle.ApplaylblCardStyle();
            lblPublicationsCount.ApplaylblCardStyle();
            lblUnpublishedProductions.ApplaylblCardStyle();
            lblUnpublishedProductionsCount.ApplaylblCardStyle();
            lblActivityTitle.ApplaylblCardStyle();
            lblActivityDescription.Font = FontManager.Normal();

            // تنظیم نمایش فارسی گزارش فعالیت‌ها
            lblActivityDescription.RightToLeft = RightToLeft.Yes;
            lblActivityDescription.TextAlign = ContentAlignment.TopLeft;
            lblActivityDescription.AutoSize = false;
            lblActivityDescription.AutoEllipsis = false;
        }

        public void LoadDashboardData()
        {
            try
            {
                using var db = new AppDbContext();

                // تعداد محتواها
                int contentsCount = db.Contents.Count();

                // تعداد تولیدات
                int productionsCount = db.Productions.Count(p => p.ProductionDate != null);

                // تعداد انتشارها
                int publicationsCount = db.Publications.Count();

                // تعداد تولیدات در حال انجام
                int inProgressCount = db.Productions.Count(
                    x => x.ProductionDate == null);

                // تعداد تولیدات تکمیل‌شده و منتشرنشده
                int unpublishedProductionsCount =
                    db.Productions.Count(p =>
                        p.ProductionDate != null &&
                        !db.Publications.Any(pub =>
                            pub.ProductionId == p.Id));

                // تعداد محتوای تولید نشده.
                var uniqueCount = db.Productions
                    .Where(p => p.ContentId != null) 
                    .Select(p => p.ContentId)
                    .Distinct()
                    .Count();
                int UnproducedcontentCount = contentsCount - uniqueCount;

                // نمایش آمار
                lblContentsCount.Text = contentsCount.ToString("N0");

                lblProductionsCount.Text = productionsCount.ToString("N0");

                lblPublicationsCount.Text = publicationsCount.ToString("N0");

                lblInProgressCount.Text = inProgressCount.ToString("N0");

                lblUnpublishedProductionsCount.Text = unpublishedProductionsCount.ToString("N0");

                lblUnproducedcontentCount.Text = UnproducedcontentCount.ToString("N0");

                // دریافت ۱۰ فعالیت آخر
                LoadRecentActivities(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت اطلاعات داشبورد:\n\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadRecentActivities(AppDbContext db)
        {
            var activities = db.ActivityLogs
                .OrderByDescending(x => x.ActivityDate)
                .ThenByDescending(x => x.Id)
                .Take(10)
                .Select(x => new
                {
                    x.Description,
                    x.ActionType,
                    x.ActivityDate
                })
                .ToList();

            if (activities.Count == 0)
            {
                lblActivityDescription.Text =
                    "هنوز فعالیتی برای نمایش ثبت نشده است.";

                return;
            }

            var lines = new List<string>();

            foreach (var activity in activities)
            {
                string actionText =
                    activity.ActionType == ActivityActionTypes.Create
                        ? "افزوده شد"
                        : activity.ActionType == ActivityActionTypes.Update
                            ? "ویرایش شد"
                            : "ثبت شد";

                string dateText = activity.ActivityDate.ToString(
                    "yyyy/MM/dd HH:mm");

                lines.Add(
                    $"{actionText}: {activity.Description}\n{dateText}");
            }

            lblActivityDescription.Text =
                string.Join(
                    Environment.NewLine + Environment.NewLine,
                    lines);
        }
    }
}