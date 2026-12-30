using Chanel_Reports.Class;
using Chanel_Reports.Services;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chanel_Reports.Data
{
    public static class StorageSettingsHelper
    {
        public static string GetDefaultRootPath(string folderName)
        {
            string documentsPath = Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments);

            return Path.Combine(documentsPath, folderName);
            //return Path.Combine(documentsPath, "ProjectManager", folderName);

        }

        public static string GetProductionRootPath(AppDbContext db)
        {
            var settings = db.AppSettings
                .FirstOrDefault(x => x.Id == 1);

            return !string.IsNullOrWhiteSpace(settings?.ProductionRootPath)
                ? settings.ProductionRootPath
                : GetDefaultRootPath("تولیدات");
        }

        public static string GetContentRootPath(AppDbContext db)
        {
            var settings = db.AppSettings
                .FirstOrDefault(x => x.Id == 1);

            return !string.IsNullOrWhiteSpace(settings?.ContentRootPath)
                ? settings.ContentRootPath
                : GetDefaultRootPath("محتوا");
        }

        public static bool EnsureConfigured()
        {
            try
            {
                string productionPath = GetDefaultRootPath("تولیدات");
                string contentPath = GetDefaultRootPath("محتوا");

                using (var db = new AppDbContext())
                {
                    bool isConfigured = db.AppSettings
                        .Any(x => x.Id == 1);

                    if (isConfigured)
                    {
                        return true;
                    }
                }

                var result = MessageBox.Show(
                    "مسیر ذخیره‌سازی هنوز توسط شما تنظیم نشده است.\n\n" +
                    "در صورت تأیید، مسیرهای پیش‌فرض زیر استفاده خواهند شد:\n\n" +
                    productionPath + "\n" +
                    contentPath + "\n\n" +
                    "اگر می‌خواهید مسیر اختصاصی انتخاب کنید، " +
                    "انصراف را بزنید و از قسمت تنظیمات اقدام کنید.\n\n" +
                    "آیا با مسیرهای پیش‌فرض موافق هستید؟",
                    "تأیید مسیر ذخیره‌سازی",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return false;

                using (var db = new AppDbContext())
                {
                    var settings = new AppSetting
                    {
                        Id = 1,
                        ProductionRootPath = productionPath,
                        ContentRootPath = contentPath
                    };

                    db.AppSettings.Add(settings);
                    db.SaveChanges();

                    using var transaction = db.Database.BeginTransaction();
                    ActivityLogService.Log(
                        db, 
                        ActivityEntityTypes.StorageSettings, 
                        settings.Id, 
                        true,
                        "مسیرهای ذخیره‌سازی محتوا و تولید تغییر کردند.");

                    transaction.Commit();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ثبت تنظیمات مسیر:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
    }
}