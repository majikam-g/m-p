using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using Chanel_Reports.Data;
using Chanel_Reports.Services;
using Chanel_Reports.Fonts;
using Chanel_Reports.Class.Styles;

namespace Chanel_Reports.Forms
{
    public partial class ReportsPage : UserControl
    {
        private bool _loadingFilters;

        private readonly PrintDocument _printDocument = new();
        private int _printRowIndex;
        private string _reportTitle = "";

        public ReportsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            pnlReportHeader.ApplaypnlTitlesStyle2();
            lblReportTitle.ApplaylblTitleStyle2();
            pnlContentReport.ApplaypnlPageContentStyle();
            lblReportType.ApplaylblAddEditStyle();
            lblReportType.ApplaylblAddEditStyle();
            lblMainTopic.ApplaylblAddEditStyle();
            lblSubTopic.ApplaylblAddEditStyle();
            lblFormat.ApplaylblAddEditStyle();
            lblContentProducer.ApplaylblAddEditStyle();
            lblProducer.ApplaylblAddEditStyle();
            lblBranch.ApplaylblAddEditStyle();
            lblFromDate.ApplaylblAddEditStyle();
            lblToDate.ApplaylblAddEditStyle();
            dtpFromDate.ApplaydatetpStyle();
            dtpToDate.ApplaydatetpStyle();
            btnShowReport.ApplayAddButtonOnlyStyle();
            btnExportExcel.ApplayAddButtonOnlyStyle();
            dgvReport.ApplayDGVStyle();

            ConfigureGrid();

            cmbReportType.Items.AddRange(new object[]
            {
                "محتوا",
                "تولید",
                "انتشار",
                "تهیه‌کنندگان محتوا",
                "تولیدکنندگان",
                "موضوعات",
                "قالب > تولید",
                "قالب > انتشار"
            });

            cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;

            cmbMainTopic.SelectedIndexChanged += cmbMainTopic_SelectedIndexChanged;

            btnShowReport.Click += btnShowReport_Click;
            btnExportExcel.Click -= btnExportExcel_Click;
            btnExportExcel.Click += btnExportExcel_Click;

            chkOnlySupplied.CheckedChanged += chkOnlySupplied_CheckedChanged;

            dtpFromDate.Checked = false;
            dtpToDate.Checked = false;

            cmbReportType.SelectedIndex = 0;

            LoadFilters();
        }

        // ----------------------------------------
        // تنظیم جدول
        // ----------------------------------------

        private void ConfigureGrid()
        {
            dgvReport.AutoGenerateColumns = true;

            dgvReport.RightToLeft = RightToLeft.Yes;
            dgvReport.RowHeadersVisible = false;

            dgvReport.AllowUserToOrderColumns = true;
        }

        // ----------------------------------------
        // بارگذاری فیلترها
        // ----------------------------------------

        private void LoadFilters()
        {
            try
            {
                _loadingFilters = true;

                using var db = new AppDbContext();

                SetCombo(
                    cmbMainTopic,
                    ReportService.GetMainTopics(db));

                SetCombo(
                    cmbSubTopic,
                    ReportService.GetSubTopics(db, null));

                SetCombo(
                    cmbProducer,
                    ReportService.GetProducers(db));

                SetCombo(
                    cmbContentProducer,
                    ReportService.GetContentProducers(db));

                SetCombo(
                    cmbBranch,
                    ReportService.GetBranches(db));

                SetCombo(
                    cmbFormat,
                    ReportService.GetFormates(db));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری فیلترهای گزارش:\n\n" +
                    ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _loadingFilters = false;
            }
        }

        private void SetCombo(ComboBox combo, List<ReportFilterItem> items)
        {
            var list = new List<ReportFilterItem>
            {
                new()
                {
                    Id = null,
                    Title = "همه"
                }
            };

            list.AddRange(items);

            combo.DataSource = list;
            combo.DisplayMember = nameof(ReportFilterItem.Title);
            combo.ValueMember = nameof(ReportFilterItem.Id);
            combo.SelectedIndex = 0;
        }

        private int? GetSelectedId(ComboBox combo)
        {
            if (combo.SelectedValue is int id)
                return id;

            return null;
        }

        // ----------------------------------------
        // تغییر موضوع اصلی
        // ----------------------------------------

        private void cmbMainTopic_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadingFilters)
                return;

            try
            {
                using var db = new AppDbContext();

                int? mainTopicId = GetSelectedId(cmbMainTopic);

                SetCombo(
                    cmbSubTopic,
                    ReportService.GetSubTopics(
                        db,
                        mainTopicId));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری موضوعات فرعی:\n\n" +
                    ex.Message);
            }
        }

        // ----------------------------------------
        // تغییر نوع گزارش
        // ----------------------------------------

        private void cmbReportType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string type = cmbReportType.Text;

            bool isContent = type == "محتوا";
            bool isProduction = type == "تولید";
            bool isPublication = type == "انتشار";
            bool isContentProducer = type == "تهیه‌کنندگان محتوا";
            bool isProducer = type == "تولیدکنندگان";
            bool isTopic = type == "موضوعات";

            //bool showDate = isContent || isProduction || isPublication;

            bool showProducer = isProduction || isPublication || isProducer;

            bool showContentProducer = isContent || isContentProducer;

            bool showBranch = isProduction || isPublication || isProducer;

            bool showFormat = isProduction || isPublication || isProducer || isTopic;

            bool DateFilter = isProduction || isProducer;

            SetFilterVisible(cmbMainTopic, lblMainTopic, true);

            SetFilterVisible(cmbSubTopic, lblSubTopic, true);

            //SetFilterVisible(dtpFromDate, lblFromDate, showDate);

            //SetFilterVisible(dtpToDate, lblToDate, showDate);

            SetFilterVisible(cmbProducer, lblProducer, showProducer);

            SetFilterVisible(cmbContentProducer, lblContentProducer, showContentProducer);

            SetFilterVisible(cmbBranch, lblBranch, showBranch);

            SetFilterVisible(cmbFormat, lblFormat, showFormat);

            chkOnlySupplied.Visible = isPublication;

            gbDateFilter.Visible = DateFilter;

            cmbProducer.Enabled = !(isPublication && chkOnlySupplied.Checked);

            cmbBranch.Enabled = !(isPublication && chkOnlySupplied.Checked);
        }

        private void SetFilterVisible(Control control, Control label, bool visible)
        {
            control.Visible = visible;
            label.Visible = visible;
        }

        // ----------------------------------------
        // فیلتر تأمینی
        // ----------------------------------------

        private void chkOnlySupplied_CheckedChanged(object? sender, EventArgs e)
        {
            bool enabled = !chkOnlySupplied.Checked;

            cmbProducer.Enabled = enabled;
            cmbBranch.Enabled = enabled;
        }

        // ----------------------------------------
        // نمایش گزارش
        // ----------------------------------------

        private void btnShowReport_Click(object? sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex < 0)
                return;

            try
            {
                string reportType = cmbReportType.Text;

                var filter = new ReportFilter
                {
                    MainTopicId = GetSelectedId(cmbMainTopic),
                    SubTopicId = GetSelectedId(cmbSubTopic),

                    ProducerId = GetSelectedId(cmbProducer),

                    ContentProducerId = GetSelectedId(cmbContentProducer),

                    BranchId = GetSelectedId(cmbBranch),

                    FormatId = GetSelectedId(cmbFormat),

                    OnlySupplied = chkOnlySupplied.Checked,

                    OnlyProDate = rbProductionDate.Checked,

                    FromDate = dtpFromDate.Visible && dtpFromDate.Checked
                        ? DateOnly.FromDateTime(dtpFromDate.Value) : null,

                    ToDate = dtpToDate.Visible && dtpToDate.Checked
                        ? DateOnly.FromDateTime(dtpToDate.Value) : null
                };

                if (filter.FromDate.HasValue &&
                    filter.ToDate.HasValue &&
                    filter.FromDate > filter.ToDate)
                {
                    MessageBox.Show(
                        "تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

                    return;
                }

                using var db = new AppDbContext();

                var result = ReportService.GetReport(db, reportType, filter);

                dgvReport.DataSource = result;

                _reportTitle = "گزارش " + reportType;

                btnExportExcel.Enabled = result.Rows.Count > 0;

                if (result.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "موردی مطابق فیلترهای انتخاب‌شده یافت نشد.",
                        "گزارش",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در تهیه گزارش:\n\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // دکمه خروجی اکسل
        private void btnExportExcel_Click(object? sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("اطلاعاتی برای خروجی گرفتن وجود ندارد.");
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"گزارش_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                Title = "ذخیره گزارش اکسل"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                DataTable table = new DataTable();

                foreach (DataGridViewColumn column in dgvReport.Columns)
                {
                    if (column.Visible)
                        table.Columns.Add(column.HeaderText);
                }

                foreach (DataGridViewRow gridRow in dgvReport.Rows)
                {
                    if (gridRow.IsNewRow)
                        continue;

                    DataRow row = table.NewRow();

                    int index = 0;

                    foreach (DataGridViewColumn column in dgvReport.Columns)
                    {
                        if (!column.Visible)
                            continue;

                        row[index++] = gridRow.Cells[column.Index].Value
                            ?? DBNull.Value;
                    }

                    table.Rows.Add(row);
                }

                ExcelExportService.ExportDataTable(
                    table,
                    dialog.FileName);

                MessageBox.Show(
                    "فایل اکسل با موفقیت ایجاد شد.",
                    "خروجی اکسل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (MessageBox.Show(
                    "آیا فایل خروجی باز شود؟",
                    "باز کردن فایل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = dialog.FileName,
                            UseShellExecute = true
                        });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ایجاد فایل اکسل:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

}