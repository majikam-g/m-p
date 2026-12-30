using Chanel_Reports.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chanel_Reports.Services
{
    public static class DatabaseBackupService
    {
        public static string CreateBackup(string backupFolder)
        {
            if (string.IsNullOrWhiteSpace(backupFolder))
                throw new InvalidOperationException(
                    "مسیر پشتیبان‌گیری مشخص نشده است.");

            string databasePath = AppDbContext.DatabasePath;

            if (!File.Exists(databasePath))
                throw new FileNotFoundException(
                    "فایل دیتابیس پیدا نشد.", databasePath);

            Directory.CreateDirectory(backupFolder);

            string fileName =
                $"ProjectManager_{DateTime.Now:yyyyMMdd_HHmmss_fff}.db";

            string backupPath =
                Path.Combine(backupFolder, fileName);

            using var source = new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = databasePath,
                    Mode = SqliteOpenMode.ReadOnly
                }.ToString());

            using var destination = new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = backupPath,
                    Mode = SqliteOpenMode.ReadWriteCreate
                }.ToString());

            source.Open();
            destination.Open();

            source.BackupDatabase(destination);

            return backupPath;
        }

        public static void RestoreBackup(string backupPath)
        {
            if (!File.Exists(backupPath))
                throw new FileNotFoundException(
                    "فایل پشتیبان پیدا نشد.", backupPath);

            string databasePath = AppDbContext.DatabasePath;

            string? databaseFolder =
                Path.GetDirectoryName(databasePath);

            if (string.IsNullOrWhiteSpace(databaseFolder))
                throw new InvalidOperationException(
                    "مسیر دیتابیس معتبر نیست.");

            Directory.CreateDirectory(databaseFolder);

            string tempPath = Path.Combine(
                databaseFolder,
                $"RestoreCheck_{Guid.NewGuid():N}.db");

            try
            {
                // ابتدا فایل پشتیبان را به دیتابیس موقت منتقل می‌کنیم.
                using (var source = new SqliteConnection(
                    new SqliteConnectionStringBuilder
                    {
                        DataSource = backupPath,
                        Mode = SqliteOpenMode.ReadOnly
                    }.ToString()))
                using (var temp = new SqliteConnection(
                    new SqliteConnectionStringBuilder
                    {
                        DataSource = tempPath,
                        Mode = SqliteOpenMode.ReadWriteCreate
                    }.ToString()))
                {
                    source.Open();
                    temp.Open();

                    source.BackupDatabase(temp);

                    using var command = temp.CreateCommand();
                    command.CommandText = "PRAGMA integrity_check;";

                    string? result = command.ExecuteScalar()?.ToString();

                    if (!string.Equals(
                        result, "ok",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "فایل پشتیبان سالم نیست.");
                    }
                }

                // تمام DbContextها و اتصال‌های برنامه باید بسته باشند.
                SqliteConnection.ClearAllPools();

                using var sourceRestore = new SqliteConnection(
                    new SqliteConnectionStringBuilder
                    {
                        DataSource = tempPath,
                        Mode = SqliteOpenMode.ReadOnly
                    }.ToString());

                using var destinationRestore = new SqliteConnection(
                    new SqliteConnectionStringBuilder
                    {
                        DataSource = databasePath,
                        Mode = SqliteOpenMode.ReadWriteCreate
                    }.ToString());

                sourceRestore.Open();
                destinationRestore.Open();

                sourceRestore.BackupDatabase(destinationRestore);
            }
            finally
            {
                SqliteConnection.ClearAllPools();

                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (File.Exists(tempPath))
                    File.Delete(tempPath);

                string walPath = tempPath + "-wal";
                string shmPath = tempPath + "-shm";

                if (File.Exists(walPath))
                    File.Delete(walPath);

                if (File.Exists(shmPath))
                    File.Delete(shmPath);
            }
        }
        //الزام پشتیبان‌گیری قبل از آپدیت
        public static string CreateRequiredBackup()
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
                throw new InvalidOperationException(
                    "مسیر پشتیبان‌گیری تنظیم نشده یا در دسترس نیست.");
            }

            return CreateBackup(backupFolder);
        }
    }
}


