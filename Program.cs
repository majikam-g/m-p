using Chanel_Reports.Data;
using Chanel_Reports.Forms;
using Chanel_Reports.Services;
using Chanel_Reports.Fonts;
using Microsoft.EntityFrameworkCore;

namespace Chanel_Reports
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            ApplicationConfiguration.Initialize();

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در آماده‌سازی دیتابیس برنامه:\n\n" + ex.Message,
                    "خطای دیتابیس",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            FontManager.LoadFonts();

            Application.Run(new MainForm());
        }
    }
}