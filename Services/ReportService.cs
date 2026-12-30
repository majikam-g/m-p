using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chanel_Reports.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Chanel_Reports.Services
{
    public class ReportFilter
    {
        public int? MainTopicId { get; set; }
        public int? SubTopicId { get; set; }
        public int? ProducerId { get; set; }
        public int? ContentProducerId { get; set; }
        public int? BranchId { get; set; }
        public int? FormatId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }

        public bool OnlySupplied { get; set; }
        public bool OnlyProDate { get; set; }
    }

    public class ReportFilterItem
    {
        public int? Id { get; set; }
        public string Title { get; set; } = "";

        public override string ToString() => Title;
    }

    public static class ReportService
    {
        // فراخوانی موضوع اصلی
        public static List<ReportFilterItem> GetMainTopics(AppDbContext db)
        {
            return db.MainTopics
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .Select(x => new ReportFilterItem
                {
                    Id = x.Id,
                    Title = x.Title
                })
                .ToList();
        }

        // فراخوانی موضوع فرعی
        public static List<ReportFilterItem> GetSubTopics(AppDbContext db, int? mainTopicId)
        {
            var query = db.SubTopics.AsNoTracking();

            if (mainTopicId.HasValue)
                query = query.Where(x =>
                    x.MainTopicId == mainTopicId.Value);

            return query
                .OrderBy(x => x.Title)
                .Select(x => new ReportFilterItem
                {
                    Id = x.Id,
                    Title = x.Title
                })
                .ToList();
        }

        // فراخوانی تولیدکننده
        public static List<ReportFilterItem> GetProducers(AppDbContext db)
        {
            return db.Producers
                .AsNoTracking()
                .OrderBy(x => x.FullName)
                .Select(x => new ReportFilterItem
                {
                    Id = x.Id,
                    Title = x.FullName
                })
                .ToList();
        }

        // فراخوانی تهبه کننده محتوا
        public static List<ReportFilterItem> GetContentProducers(AppDbContext db)
        {
            return db.ContentProducers
                .AsNoTracking()
                .OrderBy(x => x.FullName)
                .Select(x => new ReportFilterItem
                {
                    Id = x.Id,
                    Title = x.FullName
                })
                .ToList();
        }

        // فراخوانی شعبه ها
        public static List<ReportFilterItem> GetBranches(AppDbContext db)
        {
            return db.Branches
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .Select(x => new ReportFilterItem
                {
                    Id = x.Id,
                    Title = x.Title
                })
                .ToList();
        }

        // فراخوانی قالب ها
        public static List<ReportFilterItem> GetFormates(AppDbContext db)
        {
            return db.ProductionFormats
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .Select(x => new ReportFilterItem
                {
                    Id = x.Id,
                    Title = x.Title
                })
                .ToList();
        }

        // فراخوانی براساس نوع گزارش
        public static DataTable GetReport(AppDbContext db, string reportType, ReportFilter filter)
        {
            return reportType switch
            {
                "محتوا" => GetContentsReport(db, filter),
                "تولید" => GetProductionsReport(db, filter),
                "انتشار" => GetPublicationsReport(db, filter),
                "تهیه‌کنندگان محتوا" => GetContentProducersReport(db, filter),
                "تولیدکنندگان" => GetProducersReport(db, filter),
                "موضوعات" => GetTopicsReport(db, filter),

                _ => new DataTable()
            };
        }

        // ----------------------------------------
        // گزارش محتوا
        // ----------------------------------------
        private static DataTable GetContentsReport(AppDbContext db, ReportFilter f)
        {
            var query = db.Contents
                .AsNoTracking()
                .AsQueryable();

            if (f.FromDate.HasValue)
                query = query.Where(x =>
                    x.ContentDate >= f.FromDate.Value);

            if (f.ToDate.HasValue)
                query = query.Where(x =>
                    x.ContentDate <= f.ToDate.Value);

            if (f.ContentProducerId.HasValue)
                query = query.Where(x =>
                    x.ContentProducerId == f.ContentProducerId.Value);

            if (f.MainTopicId.HasValue)
                query = query.Where(x =>
                    x.MainTopicId == f.MainTopicId.Value);

            if (f.SubTopicId.HasValue)
                query = query.Where(x =>
                    x.SubTopicId == f.SubTopicId.Value);

            var rows = query
                .OrderByDescending(x => x.ContentDate)
                .Select(x => new
                {
                    x.Code,
                    x.ContentDate,
                    x.Title,
                    ContentProducer = x.ContentProducer.FullName,
                    MainTopic = x.MainTopic.Title,
                    SubTopic = x.SubTopic != null
                        ? x.SubTopic.Title
                        : ""
                })
                .ToList();

            var table = CreateTable(
                "کد محتوا",
                "تاریخ",
                "عنوان",
                "تهیه‌کننده",
                "موضوع اصلی",
                "موضوع فرعی");

            foreach (var x in rows)
            {
                table.Rows.Add(
                    x.Code,
                    x.ContentDate.ToString("yyyy/MM/dd"),
                    x.Title,
                    x.ContentProducer,
                    x.MainTopic,
                    x.SubTopic);
            }

            return table;
        }

        // ----------------------------------------
        // گزارش تولید
        // ----------------------------------------

        private static DataTable GetProductionsReport(AppDbContext db, ReportFilter f)
        {
            var query = db.Productions
                .AsNoTracking()
                .AsQueryable();

            if (f.OnlyProDate)
            {
                if (f.FromDate.HasValue)
                    query = query.Where(x =>
                        x.ProductionDate.HasValue &&
                        x.ProductionDate.Value >= f.FromDate.Value);

                if (f.ToDate.HasValue)
                    query = query.Where(x =>
                        x.ProductionDate.HasValue &&
                        x.ProductionDate.Value <= f.ToDate.Value);
            }
            else
            {
                if (f.FromDate.HasValue)
                    query = query.Where(x =>
                        x.DeliveryDate >= f.FromDate.Value);

                if (f.ToDate.HasValue)
                    query = query.Where(x =>
                        x.DeliveryDate <= f.ToDate.Value);
            }

            if (f.ProducerId.HasValue)
                query = query.Where(x =>
                    x.ProducerId == f.ProducerId.Value);

            if (f.BranchId.HasValue)
                query = query.Where(x =>
                    x.BranchId == f.BranchId.Value);

            if (f.MainTopicId.HasValue)
                query = query.Where(x =>
                    x.Content.MainTopicId == f.MainTopicId.Value);

            if (f.SubTopicId.HasValue)
                query = query.Where(x =>
                    x.Content.SubTopicId == f.SubTopicId.Value);

            if (f.FormatId.HasValue)
                query = query.Where(x =>
                    x.ProductionFormatId == f.FormatId.Value);

            var rows = query
                .OrderByDescending(x => x.ProductionDate)
                .ThenByDescending(x => x.DeliveryDate)
                .Select(x => new
                {
                    x.Code,
                    x.Title,
                    Producer = x.Producer.FullName,
                    Branch = x.Branch.Title,
                    MainTopic = x.Content.MainTopic.Title,
                    SubTopic = x.Content.SubTopic != null
                        ? x.Content.SubTopic.Title
                        : "",
                    x.DeliveryDate,
                    x.ProductionDate,
                    Format = x.ProductionFormat.Title,
                    Quantity = x.Quantity
                })
                .ToList();

            var table = CreateTable(
                "کد تولید",
                "عنوان",
                "تولیدکننده",
                "شعبه",
                "موضوع اصلی",
                "موضوع فرعی",
                "قالب تولید",
                "تعداد/ثانیه",
                "تاریخ تحویل محتوا به تولیدکننده",
                "تاریخ تولید",
                "وضعیت تولید"
                );

            foreach (var x in rows)
            {
                table.Rows.Add(
                    x.Code,
                    x.Title,
                    x.Producer,
                    x.Branch,
                    x.MainTopic,
                    x.SubTopic,
                    x.Format,
                    x.Quantity,
                    x.DeliveryDate.ToString("yyyy/MM/dd"),
                    x.ProductionDate?.ToString("yyyy/MM/dd") ?? "",
                    x.ProductionDate.HasValue
                        ? "تکمیل‌شده"
                        : "در حال انجام");
            }

            return table;
        }

        // ----------------------------------------
        // گزارش انتشار
        // ----------------------------------------

        private static DataTable GetPublicationsReport(AppDbContext db, ReportFilter f)
        {
            var query = db.Publications
                .AsNoTracking()
                .AsQueryable();

            if (f.FromDate.HasValue)
                query = query.Where(x =>
                    x.PublicationDate >= f.FromDate.Value);

            if (f.ToDate.HasValue)
                query = query.Where(x =>
                    x.PublicationDate <= f.ToDate.Value);

            if (f.OnlySupplied)
            {
                query = query.Where(x =>
                    x.ProductionId == null);
            }
            else
            {
                query = query.Where(x =>
                    x.ProductionId != null);

                if (f.ProducerId.HasValue)
                    query = query.Where(x =>
                        x.Production!.ProducerId ==
                        f.ProducerId.Value);

                if (f.BranchId.HasValue)
                    query = query.Where(x =>
                        x.Production!.BranchId ==
                        f.BranchId.Value);

                if (f.FormatId.HasValue)
                    query = query.Where(x =>
                        x.ProductionFormatId == f.FormatId.Value);
            }

            if (f.MainTopicId.HasValue)
                query = query.Where(x =>
                    x.ProductionId != null
                        ? x.Production!.Content.MainTopicId ==
                            f.MainTopicId.Value
                        : x.MainTopicId == f.MainTopicId.Value);

            if (f.SubTopicId.HasValue)
                query = query.Where(x =>
                    x.ProductionId != null
                        ? x.Production!.Content.SubTopicId ==
                            f.SubTopicId.Value
                        : x.SubTopicId == f.SubTopicId.Value);

            var rows = query
                .OrderByDescending(x => x.PublicationDate)
                .Select(x => new
                {
                    x.Code,
                    x.Title,
                    Producer = x.ProductionId == null
                        ? "تأمینی"
                        : x.Production!.Producer.FullName,
                    MainTopic = x.ProductionId != null
                        ? x.Production!.Content.MainTopic.Title
                        : x.MainTopic != null
                            ? x.MainTopic.Title
                            : "",
                    SubTopic = x.ProductionId != null
                        ? x.Production!.Content.SubTopic != null
                            ? x.Production.Content.SubTopic.Title
                            : ""
                        : x.SubTopic != null
                            ? x.SubTopic.Title
                            : "",
                    Format = x.ProductionId != null
                            ? x.Production!.ProductionFormat.Title
                            : x.ProductionFormatId != null
                                ? x.ProductionFormat.Title
                                : "",
                    Quantity = x.ProductionId != null
                            ? x.Production!.Quantity.ToString()
                            : x.ProductionFormatId != null
                                ? x.Quantity.ToString()
                                : "",
                    x.PublicationDate,
                    x.Link
                })
                .ToList();

            var table = CreateTable(
                "کد انتشار",
                "تاریخ انتشار",
                "عنوان",
                "تولیدکننده",
                "موضوع اصلی",
                "موضوع فرعی",
                "قالب",
                "تعداد/ثانیه",
                "لینک");

            foreach (var x in rows)
            {
                table.Rows.Add(
                    x.Code,
                    x.PublicationDate.ToString("yyyy/MM/dd"),
                    x.Title,
                    x.Producer,
                    x.MainTopic,
                    x.SubTopic,
                    x.Format,
                    x.Quantity,
                    x.Link
                    );
            }

            return table;
        }

        // ----------------------------------------
        // گزارش تهیه‌کنندگان محتوا
        // ----------------------------------------

        private static DataTable GetContentProducersReport(AppDbContext db, ReportFilter f)
        {
            var query = db.Contents
                .AsNoTracking()
                .AsQueryable();

            if (f.ContentProducerId.HasValue)
                query = query.Where(x =>
                    x.ContentProducerId == f.ContentProducerId.Value);

            if (f.MainTopicId.HasValue)
                query = query.Where(x =>
                    x.MainTopicId == f.MainTopicId.Value);

            if (f.SubTopicId.HasValue)
                query = query.Where(x =>
                    x.SubTopicId == f.SubTopicId.Value);

            var rows = query
                .OrderBy(x => x.ContentProducer.FullName)
                .ThenByDescending(x => x.ContentDate)
                .Select(x => new
                {
                    Producer = x.ContentProducer.FullName,
                    x.Code,
                    x.Title,
                    MainTopic = x.MainTopic.Title,
                    SubTopic = x.SubTopic != null
                        ? x.SubTopic.Title
                        : "",
                    x.ContentDate
                })
                .ToList();

            var table = CreateTable(
                "تهیه‌کننده محتوا",
                "کد محتوا",
                "عنوان",
                "موضوع اصلی",
                "موضوع فرعی",
                "تاریخ");

            foreach (var x in rows)
            {
                table.Rows.Add(
                    x.Producer,
                    x.Code,
                    x.Title,
                    x.MainTopic,
                    x.SubTopic,
                    x.ContentDate.ToString("yyyy/MM/dd"));
            }

            return table;
        }

        // ----------------------------------------
        // گزارش تولیدکنندگان
        // ----------------------------------------

        private static DataTable GetProducersReport(AppDbContext db, ReportFilter f)
        {
            var query = db.Productions
                .AsNoTracking()
                .AsQueryable();

            if (f.OnlyProDate)
            {
                if (f.FromDate.HasValue)
                    query = query.Where(x =>
                        x.ProductionDate.HasValue &&
                        x.ProductionDate.Value >= f.FromDate.Value);

                if (f.ToDate.HasValue)
                    query = query.Where(x =>
                        x.ProductionDate.HasValue &&
                        x.ProductionDate.Value <= f.ToDate.Value);
            }
            else
            {
                if (f.FromDate.HasValue)
                    query = query.Where(x =>
                        x.DeliveryDate >= f.FromDate.Value);

                if (f.ToDate.HasValue)
                    query = query.Where(x =>
                        x.DeliveryDate <= f.ToDate.Value);
            }

            if (f.ProducerId.HasValue)
                query = query.Where(x =>
                    x.ProducerId == f.ProducerId.Value);

            if (f.BranchId.HasValue)
                query = query.Where(x =>
                    x.BranchId == f.BranchId.Value);

            if (f.MainTopicId.HasValue)
                query = query.Where(x =>
                    x.Content.MainTopicId == f.MainTopicId.Value);

            if (f.SubTopicId.HasValue)
                query = query.Where(x =>
                    x.Content.SubTopicId == f.SubTopicId.Value);

            if (f.FormatId.HasValue)
                query = query.Where(x =>
                    x.ProductionFormatId == f.FormatId.Value);

            var rows = query
                .OrderBy(x => x.Producer.FullName)
                .ThenByDescending(x => x.ProductionDate)
                .Select(x => new
                {
                    Producer = x.Producer.FullName,
                    x.Code,
                    x.Title,
                    Branch = x.Branch.Title,
                    MainTopic = x.Content.MainTopic.Title,
                    SubTopic = x.Content.SubTopic != null
                        ? x.Content.SubTopic.Title
                        : "",
                    x.DeliveryDate,
                    x.ProductionDate,
                    x.ProductionFormat,
                    x.Quantity
                })
                .ToList();

            var table = CreateTable(
                "تولیدکننده",
                "کد تولید",
                "عنوان",
                "شعبه",
                "موضوع اصلی",
                "موضوع فرعی",
                "قالب",
                "تعداد/ثانیه",
                "تاریخ تحویل",
                "تاریخ تولید",
                "وضعیت");

            foreach (var x in rows)
            {
                table.Rows.Add(
                    x.Producer,
                    x.Code,
                    x.Title,
                    x.Branch,
                    x.MainTopic,
                    x.SubTopic,
                    x.ProductionFormat,
                    x.Quantity,
                    x.DeliveryDate.ToString("yyyy/MM/dd"),
                    x.ProductionDate?.ToString("yyyy/MM/dd") ?? "",
                    x.ProductionDate.HasValue
                        ? "تکمیل‌شده"
                        : "در حال انجام");
            }

            return table;
        }

        // ----------------------------------------
        // گزارش موضوعات
        // ----------------------------------------

        private static DataTable GetTopicsReport(AppDbContext db, ReportFilter f)
        {
            var table = CreateTable(
                "نوع موضوع",
                "موضوع اصلی",
                "موضوع فرعی",
                "تعداد محتوا",
                "تعداد تولید",
                "تعداد انتشار");

            var topics = db.MainTopics
                .AsNoTracking()
                .Where(x => !f.MainTopicId.HasValue ||
                            x.Id == f.MainTopicId.Value)
                .Select(x => new
                {
                    x.Id,
                    x.Title
                })
                .ToList();

            foreach (var main in topics)
            {
                int contentCount = db.Contents.Count(x =>
                    x.MainTopicId == main.Id);

                int productionCount = db.Productions.Count(x =>
                    x.Content.MainTopicId == main.Id);

                int publicationCount = db.Publications.Count(x =>
                    x.ProductionId != null
                        ? x.Production!.Content.MainTopicId == main.Id
                        : x.MainTopicId == main.Id);

                if (!f.SubTopicId.HasValue)
                {
                    table.Rows.Add(
                        "موضوع اصلی",
                        main.Title,
                        "",
                        contentCount,
                        productionCount,
                        publicationCount);
                }

                var subTopics = db.SubTopics
                    .AsNoTracking()
                    .Where(x => x.MainTopicId == main.Id &&
                        (!f.SubTopicId.HasValue ||
                         x.Id == f.SubTopicId.Value))
                    .Select(x => new
                    {
                        x.Id,
                        x.Title
                    })
                    .ToList();

                foreach (var sub in subTopics)
                {
                    int subContentCount = db.Contents.Count(x =>
                        x.SubTopicId == sub.Id);

                    int subProductionCount = db.Productions.Count(x =>
                        x.Content.SubTopicId == sub.Id);

                    int subPublicationCount = db.Publications.Count(x =>
                        x.ProductionId != null
                            ? x.Production!.Content.SubTopicId == sub.Id
                            : x.SubTopicId == sub.Id);

                    table.Rows.Add(
                        "موضوع فرعی",
                        main.Title,
                        sub.Title,
                        subContentCount,
                        subProductionCount,
                        subPublicationCount);
                }
            }

            return table;
        }

        // ----------------------------------------
        // گزارش قالب
        // ----------------------------------------

        private static DataTable GetFormatReport(AppDbContext db, ReportFilter f)
        {
            var table = CreateTable(
                "قالب",
                "تعداد/ثانیه",
                "موضوع اصلی",
                "موضوع فرعی",
                "تعداد تولید",
                "تعداد انتشار");

            var topics = db.ProductionFormats
                .AsNoTracking()
                .Where(x => !f.FormatId.HasValue ||
                            x.Id == f.FormatId.Value)
                .Select(x => new
                {
                    x.Id,
                    x.Title
                })
                .ToList();

            foreach (var main in topics)
            {
                int productionCount = db.Productions.Count(x =>
                    x.ProductionFormatId == main.Id);

                int publicationCount = db.Publications.Count(x =>
                    x.ProductionId != null
                        ? x.Production!.Content.MainTopicId == main.Id
                        : x.MainTopicId == main.Id);

                if (!f.SubTopicId.HasValue)
                {
                    table.Rows.Add(
                        "موضوع اصلی",
                        main.Title,
                        "",
                        productionCount,
                        publicationCount);
                }

                var subTopics = db.SubTopics
                    .AsNoTracking()
                    .Where(x => x.MainTopicId == main.Id &&
                        (!f.SubTopicId.HasValue ||
                         x.Id == f.SubTopicId.Value))
                    .Select(x => new
                    {
                        x.Id,
                        x.Title
                    })
                    .ToList();

                foreach (var sub in subTopics)
                {
                    int subContentCount = db.Contents.Count(x =>
                        x.SubTopicId == sub.Id);

                    int subProductionCount = db.Productions.Count(x =>
                        x.Content.SubTopicId == sub.Id);

                    int subPublicationCount = db.Publications.Count(x =>
                        x.ProductionId != null
                            ? x.Production!.Content.SubTopicId == sub.Id
                            : x.SubTopicId == sub.Id);

                    table.Rows.Add(
                        "موضوع فرعی",
                        main.Title,
                        sub.Title,
                        subContentCount,
                        subProductionCount,
                        subPublicationCount);
                }
            }

            return table;
        }

        // ----------------------------------------
        // ساخت DataTable
        // ----------------------------------------

        private static DataTable CreateTable(params string[] columns)
        {
            var table = new DataTable();

            foreach (string column in columns)
                table.Columns.Add(column, typeof(string));

            return table;
        }
    }
}