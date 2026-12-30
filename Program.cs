using Chanel_Reports.Data;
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
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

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

            var application = new System.Windows.Application
            {
                ShutdownMode = System.Windows.ShutdownMode.OnMainWindowClose
            };

            application.Run(new MainWindow());
        }
    }
}