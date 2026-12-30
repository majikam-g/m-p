using Chanel_Reports.Class.Styles;
using Chanel_Reports.Data;
using Chanel_Reports.Fonts;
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
    public partial class PublicationsPage : UserControl
    {
        public event EventHandler? AddPublicationRequested;
        public event Action<int>? EditPublicationRequested;

        public PublicationsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            publicationsHeaderPanel.ApplaypnlTitlesStyle();
            lblPublicationsTitle.ApplaylblTitleStyle();
            lblPublicationsDescription.ApplaylblDescriptionTitleStyle();
            publicationsToolbar.ApplaypnlToolbarStyle();
            txtPublicationSearch.ApplaytxtboxSearchStyle2();
            btnAddPublication.ApplayAddButtonStyle();
            dgvPublications.ApplayDGVStyle();

            btnAddPublication.Click += (s, e) => AddPublicationRequested?.Invoke(this, EventArgs.Empty);

            txtPublicationSearch.TextChanged += (s, e) => LoadPublications(txtPublicationSearch.Text.Trim());

            dgvPublications.CellDoubleClick += dgvPublications_CellDoubleClick;

            LoadPublications();
        }

        public void LoadPublications(string searchText = "")
        {
            try
            {
                using var db = new AppDbContext();

                var query = db.Publications
                    .Select(x => new
                    {
                        x.Id,
                        x.PublicationDate,
                        x.Title,
                        SourceType = x.ProductionId.HasValue
                            ? "تولید خودمان"
                            : "تأمینی",

                        MainTopic = x.ProductionId.HasValue
                            ? x.Production!.Content.MainTopic.Title
                            : x.MainTopic != null
                                ? x.MainTopic.Title
                                : "",

                        SubTopic = x.ProductionId.HasValue
                            ? x.Production!.Content.SubTopic != null
                                ? x.Production.Content.SubTopic.Title
                                : ""
                            : x.SubTopic != null
                                ? x.SubTopic.Title
                                : "",

                        ProductionFormat = x.ProductionId.HasValue
                            ? x.Production!.ProductionFormat.Title
                            : x.ProductionFormat != null
                                ? x.ProductionFormat.Title
                                : "",

                        x.Link
                    });

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x =>
                        x.Title.Contains(searchText) ||
                        x.SourceType.Contains(searchText) ||
                        x.MainTopic.Contains(searchText) ||
                        x.SubTopic.Contains(searchText) ||
                        x.ProductionFormat.Contains(searchText) ||
                        x.Link.Contains(searchText));
                }

                var publications = query
                    .OrderByDescending(x => x.PublicationDate)
                    .ToList()
                    .Select(x => new
                    {
                        x.Id,
                        PublicationDate = x.PublicationDate.ToString("yyyy/MM/dd"),
                        x.Title,
                        x.SourceType,
                        x.MainTopic,
                        x.SubTopic,
                        x.ProductionFormat,
                        x.Link
                    })
                    .ToList();

                dgvPublications.DataSource = publications;

                if (dgvPublications.Columns["Id"] != null)
                    dgvPublications.Columns["Id"].Visible = false;

                dgvPublications.Columns["PublicationDate"].HeaderText = "تاریخ انتشار";
                dgvPublications.Columns["Title"].HeaderText = "عنوان";
                dgvPublications.Columns["SourceType"].HeaderText = "نوع منبع";
                dgvPublications.Columns["MainTopic"].HeaderText = "موضوع اصلی";
                dgvPublications.Columns["SubTopic"].HeaderText = "موضوع فرعی";
                dgvPublications.Columns["ProductionFormat"].HeaderText = "قالب";
                dgvPublications.Columns["Link"].HeaderText = "لینک";

                dgvPublications.Columns["Link"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری فهرست انتشارها:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvPublications_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPublications.Rows[e.RowIndex]
                .Cells["Id"].Value is int publicationId)
            {
                EditPublicationRequested?.Invoke(publicationId);
            }
        }

        public void RefreshPublications()
        {
            LoadPublications(txtPublicationSearch.Text.Trim());
        }
    }
}
