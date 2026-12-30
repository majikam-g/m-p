using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chanel_Reports.Data
{
    using Chanel_Reports.Class;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Cryptography;

    public static class ContentFolderTransferService
    {
        private const string Pending = "Pending";
        private const string Copying = "Copying";
        private const string Verified = "Verified";
        private const string DatabaseUpdated = "DatabaseUpdated";
        private const string Completed = "Completed";

        public static int GetPendingTransferCount()
        {
            using var db = new AppDbContext();

            return db.ContentFolderTransfers
                .Count(x => x.Status != Completed);
        }

        public static int ResumePendingTransfers()
        {
            using var db = new AppDbContext();

            var transferIds = db.ContentFolderTransfers
                .Where(x => x.Status != Completed)
                .Select(x => x.Id)
                .ToList();

            int completedCount = 0;

            foreach (int transferId in transferIds)
            {
                try
                {
                    var transfer = db.ContentFolderTransfers
                        .FirstOrDefault(x => x.Id == transferId);

                    if (transfer == null)
                        continue;

                    ProcessTransfer(db, transfer);
                    completedCount++;
                }
                catch
                {
                    // خطا در LastError همان انتقال ثبت می‌شود.
                    // انتقال‌های بعدی نیز بررسی می‌شوند.
                }
            }

            return completedCount;
        }

        public static void TransferContentFolder(
            int contentId,
            int destinationContentProducerId,
            string destinationPath,
            bool overwriteExisting)
        {
            using var db = new AppDbContext();

            var content = db.Contents
                .FirstOrDefault(x => x.Id == contentId);

            if (content == null)
                throw new Exception("محتوای موردنظر پیدا نشد.");

            var destinationContentProducer = db.ContentProducers
                .FirstOrDefault(x =>
                    x.Id == destinationContentProducerId &&
                    x.IsActive);

            if (destinationContentProducer == null)
                throw new Exception(
                    "تولیدکننده محتوای مقصد پیدا نشد یا غیرفعال است.");

            if (string.IsNullOrWhiteSpace(destinationPath))
                throw new Exception("مسیر مقصد مشخص نشده است.");

            destinationPath = Path.GetFullPath(destinationPath);

            var transfer = db.ContentFolderTransfers
                .Where(x =>
                    x.ContentId == contentId &&
                    x.Status != Completed)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (transfer != null)
            {
                if (transfer.DestinationContentProducerId.HasValue &&
                    transfer.DestinationContentProducerId.Value !=
                    destinationContentProducerId)
                {
                    throw new Exception(
                        "برای این محتوا، انتقال نیمه‌تمام به تولیدکننده محتوای دیگری وجود دارد.");
                }

                if (!string.Equals(
                    transfer.DestinationPath,
                    destinationPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "برای این محتوا یک انتقال نیمه‌تمام با مقصد دیگری وجود دارد.");
                }

                if (!transfer.DestinationContentProducerId.HasValue)
                {
                    transfer.DestinationContentProducerId =
                        destinationContentProducerId;

                    transfer.UpdatedAt = DateTime.UtcNow;
                    db.SaveChanges();
                }

                ProcessTransfer(db, transfer);
                return;
            }

            if (string.IsNullOrWhiteSpace(content.StoragePath))
                throw new Exception("مسیر پوشه مبدأ محتوا خالی است.");

            string sourcePath = Path.GetFullPath(content.StoragePath);

            if (!Directory.Exists(sourcePath))
                throw new Exception("پوشه مبدأ پیدا نشد.");

            if (string.Equals(
                sourcePath,
                destinationPath,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("مسیر مبدأ و مقصد یکسان هستند.");
            }

            if (Directory.Exists(destinationPath) && !overwriteExisting)
            {
                throw new Exception(
                    "پوشه مقصد از قبل وجود دارد و تأیید جایگزینی دریافت نشده است.");
            }

            var newTransfer = new ContentFolderTransfer
            {
                ContentId = contentId,
                DestinationContentProducerId =
                    destinationContentProducerId,
                SourcePath = sourcePath,
                DestinationPath = destinationPath,
                Status = Pending
            };

            db.ContentFolderTransfers.Add(newTransfer);
            db.SaveChanges();

            newTransfer.TempPath =
                destinationPath + ".transfer-" +
                newTransfer.Id + ".tmp";

            newTransfer.UpdatedAt = DateTime.UtcNow;

            db.SaveChanges();

            ProcessTransfer(db, newTransfer);
        }

        private static void ProcessTransfer(
            AppDbContext db,
            ContentFolderTransfer transfer)
        {
            try
            {
                var content = db.Contents
                    .FirstOrDefault(x => x.Id == transfer.ContentId);

                if (content == null)
                    throw new Exception("محتوای مرتبط با انتقال پیدا نشد.");

                ContentProducer? destinationContentProducer = null;

                if (transfer.DestinationContentProducerId.HasValue)
                {
                    destinationContentProducer = db.ContentProducers
                        .FirstOrDefault(x =>
                            x.Id == transfer.DestinationContentProducerId.Value);

                    if (destinationContentProducer == null)
                        throw new Exception(
                            "تولیدکننده محتوای مقصد انتقال پیدا نشد.");
                }

                string source = transfer.SourcePath;
                string destination = transfer.DestinationPath;
                string temp = transfer.TempPath;

                if (string.IsNullOrWhiteSpace(source) ||
                    string.IsNullOrWhiteSpace(destination) ||
                    string.IsNullOrWhiteSpace(temp))
                {
                    throw new Exception("اطلاعات مسیر انتقال ناقص است.");
                }

                // مرحله اول: تهیه نسخه موقت و بررسی صحت آن
                if (transfer.Status == Pending ||
                    transfer.Status == Copying)
                {
                    if (!Directory.Exists(source))
                        throw new Exception(
                            "پوشه مبدأ برای ادامه کپی وجود ندارد.");

                    transfer.Status = Copying;
                    transfer.UpdatedAt = DateTime.UtcNow;
                    db.SaveChanges();

                    if (Directory.Exists(temp))
                        Directory.Delete(temp, true);

                    CopyDirectory(source, temp);

                    if (!AreDirectoriesIdentical(source, temp))
                        throw new Exception(
                            "بررسی صحت فایل‌های کپی‌شده ناموفق بود.");

                    transfer.Status = Verified;
                    transfer.UpdatedAt = DateTime.UtcNow;
                    db.SaveChanges();
                }

                // مرحله دوم: آماده‌سازی مقصد
                if (transfer.Status == Verified)
                {
                    if (!Directory.Exists(temp))
                    {
                        if (!Directory.Exists(source))
                            throw new Exception(
                                "مبدأ و نسخه موقت برای بازیابی موجود نیستند.");

                        CopyDirectory(source, temp);
                    }

                    if (Directory.Exists(source) &&
                        !AreDirectoriesIdentical(source, temp))
                    {
                        Directory.Delete(temp, true);
                        CopyDirectory(source, temp);

                        if (!AreDirectoriesIdentical(source, temp))
                            throw new Exception(
                                "بررسی مجدد نسخه موقت ناموفق بود.");
                    }

                    if (!Directory.Exists(destination))
                    {
                        Directory.CreateDirectory(
                            Path.GetDirectoryName(destination)!);

                        Directory.Move(temp, destination);
                    }
                    else
                    {
                        CopyDirectory(temp, destination, true);

                        if (!IsSourceContainedInDestination(temp, destination))
                            throw new Exception(
                                "بررسی فایل‌های کپی‌شده در مقصد ناموفق بود.");
                    }

                    if (Directory.Exists(source) &&
                        !IsSourceContainedInDestination(source, destination))
                    {
                        throw new Exception(
                            "تمام فایل‌های مبدأ در مقصد کپی نشده‌اند.");
                    }

                    transfer.Status = DatabaseUpdated;
                    transfer.UpdatedAt = DateTime.UtcNow;
                    db.SaveChanges();
                }

                // مرحله سوم: بررسی نهایی، حذف مبدأ و ثبت اطلاعات
                if (transfer.Status == DatabaseUpdated)
                {
                    if (!Directory.Exists(destination))
                        throw new Exception(
                            "پوشه مقصد وجود ندارد؛ مبدأ حذف نشد.");

                    if (Directory.Exists(source))
                    {
                        if (Directory.Exists(temp))
                            Directory.Delete(temp, true);

                        CopyDirectory(source, temp);

                        if (!AreDirectoriesIdentical(source, temp))
                            throw new Exception(
                                "بررسی نسخه موقت ناموفق بود.");

                        CopyDirectory(temp, destination, true);

                        if (!IsSourceContainedInDestination(
                            source, destination))
                        {
                            throw new Exception(
                                "بررسی فایل‌های مبدأ ناموفق بود؛ مبدأ حذف نشد.");
                        }

                        Directory.Delete(source, true);
                    }

                    if (Directory.Exists(temp))
                        Directory.Delete(temp, true);

                    content.StoragePath = destination;

                    if (destinationContentProducer != null)
                    {
                        content.ContentProducerId =
                            destinationContentProducer.Id;

                        destinationContentProducer.FolderPath =
                            Path.GetDirectoryName(destination)
                            ?? throw new Exception(
                                "مسیر پوشه تولیدکننده محتوا نامعتبر است.");
                    }

                    transfer.Status = Completed;
                    transfer.LastError = null;
                    transfer.UpdatedAt = DateTime.UtcNow;

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                transfer.LastError = ex.Message;
                transfer.UpdatedAt = DateTime.UtcNow;

                db.SaveChanges();

                throw;
            }
        }

        private static void CopyDirectory(
            string source,
            string destination,
            bool overwrite = false)
        {
            Directory.CreateDirectory(destination);

            foreach (string file in Directory.GetFiles(source))
            {
                string targetFile = Path.Combine(
                    destination,
                    Path.GetFileName(file));

                File.Copy(file, targetFile, overwrite);
            }

            foreach (string directory in Directory.GetDirectories(source))
            {
                string targetDirectory = Path.Combine(
                    destination,
                    Path.GetFileName(directory));

                CopyDirectory(directory, targetDirectory, overwrite);
            }
        }

        private static bool AreDirectoriesIdentical(
            string source,
            string destination)
        {
            if (!Directory.Exists(source) ||
                !Directory.Exists(destination))
                return false;

            var sourceFiles = GetRelativeFiles(source);
            var destinationFiles = GetRelativeFiles(destination);

            if (!sourceFiles.SequenceEqual(
                destinationFiles,
                StringComparer.OrdinalIgnoreCase))
                return false;

            foreach (string relativePath in sourceFiles)
            {
                string sourceFile = Path.Combine(source, relativePath);
                string destinationFile = Path.Combine(destination, relativePath);

                if (!FilesAreIdentical(sourceFile, destinationFile))
                    return false;
            }

            return true;
        }

        private static bool IsSourceContainedInDestination(
            string source,
            string destination)
        {
            if (!Directory.Exists(destination))
                return false;

            foreach (string relativePath in GetRelativeFiles(source))
            {
                string sourceFile = Path.Combine(source, relativePath);
                string destinationFile = Path.Combine(destination, relativePath);

                if (!File.Exists(destinationFile) ||
                    !FilesAreIdentical(sourceFile, destinationFile))
                    return false;
            }

            return true;
        }

        private static string[] GetRelativeFiles(string path)
        {
            return Directory.GetFiles(
                    path, "*", SearchOption.AllDirectories)
                .Select(x => Path.GetRelativePath(path, x))
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private static bool FilesAreIdentical(
            string file1,
            string file2)
        {
            var info1 = new FileInfo(file1);
            var info2 = new FileInfo(file2);

            if (info1.Length != info2.Length)
                return false;

            using var stream1 = File.OpenRead(file1);
            using var stream2 = File.OpenRead(file2);

            byte[] hash1 = SHA256.HashData(stream1);
            byte[] hash2 = SHA256.HashData(stream2);

            return CryptographicOperations.FixedTimeEquals(
                hash1, hash2);
        }
    }
}
