using Chanel_Reports.Fonts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chanel_Reports.Class.Styles
{
    public static class ControlExtensions
    {
        // عنوان صفحه ها
        public static void ApplaylblTitleStyle(this Label lbl)
        {
            lbl.AutoSize = true;
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbl.BackColor = Color.White;
            lbl.Font = FontManager.Medium();
            lbl.ForeColor = Color.FromArgb(40, 52, 70);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Location = new Point(
                lbl.Parent.ClientSize.Width - lbl.Width - lbl.Parent.Padding.Right, 16);
        }

        // عنوان صفحه ها2

        public static void ApplaylblTitleStyle2(this Label lbl)
        {
            lbl.AutoSize = true;
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbl.BackColor = Color.White;
            lbl.Font = FontManager.Medium();
            lbl.ForeColor = Color.FromArgb(40, 52, 70);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Location = new Point(
                lbl.Parent.ClientSize.Width - lbl.Width - lbl.Parent.Padding.Right, 21);
        }

        // توضیحات عنوان صفحه ها
        public static void ApplaylblDescriptionTitleStyle(this Label lbl)
        {
            lbl.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            lbl.BackColor = Color.White;
            lbl.Font = FontManager.Light(8);
            lbl.ForeColor = Color.FromArgb(120, 132, 150);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Location = new Point(
                lbl.Parent.ClientSize.Width - lbl.Width - lbl.Parent.Padding.Right, 50);
        }

        // لیبل فیلدها در پنل های افزودن و ویرایش
        public static void ApplaylblAddEditStyle(this Label lbl)
        {
            lbl.AutoSize = false;
            lbl.Dock = DockStyle.Top;
            lbl.BackColor = Color.White;
            lbl.Font = FontManager.Normal();
            lbl.ForeColor = Color.Black;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Height = 30;
        }

        // لیبل های داشبورد
        public static void ApplaylblCardStyle(this Label lbl)
        {
            lbl.Font = FontManager.Medium();
        }

        // پنل عنوان صفحه ها
        public static void ApplaypnlTitlesStyle(this Panel pnl)
        {
            pnl.Padding = new Padding(0, 0, 30, 0);
            pnl.Dock = DockStyle.Top;
            pnl.Height = 80;
            pnl.BackColor = Color.White;
        }

        // پنل عنوان صفحه ها2
        public static void ApplaypnlTitlesStyle2(this Panel pnl)
        {
            pnl.Padding = new Padding(0, 0, 30, 0);
            pnl.Dock = DockStyle.Top;
            pnl.Height = 65;
            pnl.BackColor = Color.White;
        }


        // پنل نمایش محتوای صفحه داشبورد
        public static void ApplaypnlPageContentStyle(this Panel pnl)
        {
            pnl.Padding = new Padding(0, 10, 0, 0);
            pnl.Dock = DockStyle.Fill;
            pnl.BackColor = Color.FromArgb(243, 246, 250);
        }

        // پنل دکمه های بالای صفحه ها
        public static void ApplaypnlToolbarStyle(this Panel pnl)
        {
            pnl.Padding = new Padding(20, 0, 20, 0);
            pnl.Dock = DockStyle.Top;
            pnl.Height = 65;
            pnl.BackColor = Color.FromArgb(243, 246, 250);
        }

        // دکمه های افزودن
        public static void ApplayAddButtonStyle(this Button btn)
        {
            btn.Anchor = AnchorStyles.Left;
            btn.BackColor = Color.FromArgb(48, 105, 190);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = FontManager.Normal();
            btn.Location = new Point(btn.Left, 12);
            btn.Size = new Size(145, 40);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void ApplayAddButtonOnlyStyle(this Button btn)
        {
            btn.BackColor = Color.FromArgb(48, 105, 190);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = FontManager.Normal();
            btn.Size = new Size(145, 40);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        // دکمه مشاهده پوشه
        public static void ApplayOpenFolderButtonStyle(this Button btn)
        {
            btn.Anchor = AnchorStyles.Left;
            btn.BackColor = Color.FromArgb(48, 105, 190);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = FontManager.Normal();
            btn.Location = new Point(5, 12);
            btn.Size = new Size(115, 40);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        // دکمه مشاهده پوشه در صفحه های افزودن و ویرایش
        public static void ApplayOpenFolderButtonStyle2(this Button btn)
        {
            btn.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            btn.BackColor = Color.FromArgb(48, 105, 190);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = FontManager.Normal();
            btn.Size = new Size(75, 28);
            btn.Text = "بازکردن";
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        // دکمه انتخاب مسیر
        public static void ApplaypathButtonStyle(this Button btn)
        {
            btn.BackColor = Color.FromArgb(50, 125, 120);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = FontManager.Normal();
            btn.Size = new Size(80, 30);
            btn.Text = "انتخاب مسیر";
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        // تکست باکس جست جو
        public static void ApplaytxtboxSearchStyle(this TextBox txt)
        {
            txt.Multiline = true;
            txt.Size = new Size(170, 32);
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.Font = FontManager.Normal();
            txt.MaxLength = 100;
            txt.ScrollBars = ScrollBars.None;
            txt.TextAlign = HorizontalAlignment.Left;
            txt.WordWrap = false;
            txt.Anchor = AnchorStyles.Left;
            txt.Location = new Point(130, 16);
            txt.PlaceholderText = "  جست وجو کنید...";
        }

        // تکست باکس جست جو2
        public static void ApplaytxtboxSearchStyle2(this TextBox txt)
        {
            txt.Multiline = true;
            txt.Size = new Size(170, 32);
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.Font = FontManager.Normal();
            txt.MaxLength = 100;
            txt.ScrollBars = ScrollBars.None;
            txt.TextAlign = HorizontalAlignment.Left;
            txt.WordWrap = false;
            txt.Anchor = AnchorStyles.Left;
            txt.Location = new Point(15, 16);
            txt.PlaceholderText = "  جست وجو کنید...";
        }

        // جدول نمایش اطلاعات
        public static void ApplayDGVStyle(this DataGridView dgv)
        {
            dgv.Dock = DockStyle.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Font = FontManager.Normal();
            dgv.ColumnHeadersDefaultCellStyle.Font = FontManager.Medium(9);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 35;

            // رسم سفارشی عنوان ستون‌ها
            dgv.CellPainting -= Dgv_CellPainting;
            dgv.CellPainting += Dgv_CellPainting;
        }

        private static void Dgv_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1 || e.ColumnIndex < 0)
                return;

            e.Paint(
                e.CellBounds,
                DataGridViewPaintParts.Background |
                DataGridViewPaintParts.Border
            );

            TextRenderer.DrawText(
                e.Graphics,
                e.FormattedValue?.ToString() ?? string.Empty,
                e.CellStyle.Font,
                e.CellBounds,
                e.CellStyle.ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.NoPadding
            );

            e.Handled = true;
        }

        // تاریخ شمسی
        private static readonly PersianCalendar _pc = new PersianCalendar();
        public static DateTime minDate { get; } = _pc.ToDateTime(1370, 1, 1, 0, 0, 0, 0);
        public static DateTime maxDate { get; } = _pc.ToDateTime(1500, 1, 1, 0, 0, 0, 0);

        // نمایش تاریخ
        public static void ApplaydatetpStyle(this DateTimePicker datetp)
        {
            datetp.MinDate = minDate;
            datetp.MaxDate = maxDate;

            datetp.Format = DateTimePickerFormat.Custom;
            datetp.CustomFormat = "dd/MM/yyyy";
            datetp.RightToLeftLayout = false;
            datetp.RightToLeft = RightToLeft.Yes;
            datetp.Font = FontManager.Yekan();
        }

    }
}
