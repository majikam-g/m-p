using Chanel_Reports.Class;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Data;
using Chanel_Reports.Fonts;
using Chanel_Reports.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chanel_Reports.Forms.Pages
{
    public partial class ProductionFormatEditPage : UserControl
    {
        private readonly int? _formatId;

        public event EventHandler? SaveCompleted;
        public event EventHandler? CancelRequested;

        public ProductionFormatEditPage(int? formatId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            editHeaderPanel.ApplaypnlTitlesStyle2();
            formatInfoPanel.ApplaypnlPageContentStyle();
            lblFormatTitle.ApplaylblAddEditStyle();
            lblQuantityUnit.ApplaylblAddEditStyle();
            btnSaveFormat.ApplayAddButtonOnlyStyle();

            _formatId = formatId;

            cmbQuantityUnit.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbQuantityUnit.Items.Clear();
            cmbQuantityUnit.Items.Add(
                new UnitOption("Count", "تعدادی"));
            cmbQuantityUnit.Items.Add(
                new UnitOption("Minute", "مدت‌زمان"));

            cmbQuantityUnit.DisplayMember = "Title";

            btnSaveFormat.Click += btnSaveFormat_Click;
            btnCancelFormat.Click += (s, e) =>
                CancelRequested?.Invoke(this, EventArgs.Empty);

            LoadFormat();
        }

        private void LoadFormat()
        {
            if (_formatId == null)
            {
                lblEditTitle.Text = "افزودن قالب تولید";
                lblEditTitle.ApplaylblTitleStyle2();

                chkIsActive.Checked = true;
                cmbQuantityUnit.SelectedIndex = 0;
                return;
            }

            using var db = new AppDbContext();

            var format = db.ProductionFormats
                .FirstOrDefault(x => x.Id == _formatId.Value);

            if (format == null)
            {
                MessageBox.Show("قالب موردنظر پیدا نشد.");
                CancelRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            lblEditTitle.Text = "ویرایش قالب تولید";
            lblEditTitle.ApplaylblTitleStyle2();

            txtFormatTitle.Text = format.Title;
            chkIsActive.Checked = format.IsActive;

            for (int i = 0; i < cmbQuantityUnit.Items.Count; i++)
            {
                var item = (UnitOption)cmbQuantityUnit.Items[i];

                if (item.Value == format.QuantityUnit)
                {
                    cmbQuantityUnit.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnSaveFormat_Click(object? sender, EventArgs e)
        {
            string title = txtFormatTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("عنوان قالب را وارد کنید.");
                txtFormatTitle.Focus();
                return;
            }

            if (cmbQuantityUnit.SelectedItem is not UnitOption unit)
            {
                MessageBox.Show("واحد مقدار را انتخاب کنید.");
                return;
            }

            using var db = new AppDbContext();
            using var transaction = db.Database.BeginTransaction();

            bool isNew = !_formatId.HasValue;

            bool duplicate = db.ProductionFormats.Any(x =>
                x.Title == title && x.Id != (_formatId ?? 0));

            if (duplicate)
            {
                MessageBox.Show("این عنوان قبلاً ثبت شده است.");
                return;
            }

            ProductionFormat format;

            if (_formatId.HasValue)
            {
                format = db.ProductionFormats
                    .First(x => x.Id == _formatId.Value);
            }
            else
            {
                format = new ProductionFormat();
                db.ProductionFormats.Add(format);
            }

            format.Title = title;
            format.QuantityUnit = unit.Value;
            format.IsActive = chkIsActive.Checked;

            db.SaveChanges();

            ActivityLogService.Log(
                db,
                ActivityEntityTypes.ProductionFormat,
                format.Id,
                isNew,
                $"قالب تولید «{format.Title}»");

            transaction.Commit();

            SaveCompleted?.Invoke(this, EventArgs.Empty);
        }

        private sealed class UnitOption
        {
            public string Value { get; }
            public string Title { get; }

            public UnitOption(string value, string title)
            {
                Value = value;
                Title = title;
            }
        }

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpProductionFormat.SuspendLayout();
            tlpProductionFormat.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpProductionFormat.ColumnCount = 3;
                tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                tlpProductionFormat.ColumnCount = 2;
                tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlpProductionFormat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            tlpProductionFormat.ResumeLayout(true);
        }

        private void ProductionFormatEditPage_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
