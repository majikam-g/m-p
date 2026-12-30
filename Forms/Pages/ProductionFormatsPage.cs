using Chanel_Reports.Data;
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
    public partial class ProductionFormatsPage : UserControl
    {
        public event Action<int?>? EditFormatRequested;

        public ProductionFormatsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            formatsHeaderPanel.ApplaypnlTitlesStyle();
            lblFormatsTitle.ApplaylblTitleStyle();
            lblFormatsDescription.ApplaylblDescriptionTitleStyle();
            tblToolbar.ApplaypnlToolbarStyle();
            btnAddFormat.ApplayAddButtonStyle();
            txtFormatSearch.ApplaytxtboxSearchStyle2();
            dgvFormats.ApplayDGVStyle();

            btnAddFormat.Click += (s, e) =>EditFormatRequested?.Invoke(null);

            txtFormatSearch.TextChanged += (s, e) =>LoadFormats(txtFormatSearch.Text);

            dgvFormats.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 &&
                    dgvFormats.Rows[e.RowIndex].Cells["Id"].Value != null)
                {
                    int id = Convert.ToInt32(
                        dgvFormats.Rows[e.RowIndex].Cells["Id"].Value);

                    EditFormatRequested?.Invoke(id);
                }
            };

            ConfigureGrid();
            LoadFormats();
        }

        private void ConfigureGrid()
        {
            dgvFormats.ReadOnly = true;
            dgvFormats.AllowUserToAddRows = false;
            dgvFormats.AllowUserToDeleteRows = false;
            dgvFormats.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvFormats.MultiSelect = false;
            dgvFormats.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvFormats.RightToLeft = RightToLeft.Yes;
            dgvFormats.RowHeadersVisible = false;
        }

        public void LoadFormats(string searchText = "")
        {
            using var db = new AppDbContext();

            var query = db.ProductionFormats.Select(x => new
            {
                x.Id,
                x.Title,
                QuantityUnit = x.QuantityUnit == "Minute" ? "مدت‌زمان" : "تعدادی",
                IsActive = x.IsActive ? "فعال" : "غیرفعال"
            });

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(x =>
                    x.Title.Contains(searchText));

            dgvFormats.DataSource = query
                .OrderBy(x => x.Title)
                .ToList();

            dgvFormats.Columns["Id"].Visible = false;
            dgvFormats.Columns["Title"].HeaderText = "عنوان قالب";
            dgvFormats.Columns["QuantityUnit"].HeaderText = "واحد مقدار";
            dgvFormats.Columns["IsActive"].HeaderText = "وضعیت";

            dgvFormats.Columns["QuantityUnit"].DefaultCellStyle.Format = "";
        }

        public void RefreshFormats()
        {
            LoadFormats(txtFormatSearch.Text);
        }
    }
}
