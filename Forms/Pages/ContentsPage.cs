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

    public partial class ContentsPage : UserControl
    {
        public event Action<int?>? EditContentRequested;
        public event EventHandler? AddContentRequested;

        public ContentsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            contentsHeaderPanel.ApplaypnlTitlesStyle();
            contentsToolbar.ApplaypnlToolbarStyle();
            lblContentsPageTitle.ApplaylblTitleStyle();
            lblContentsPageDescription.ApplaylblDescriptionTitleStyle();
            btnAddContent.ApplayAddButtonStyle();
            btnOpenFolder.ApplayOpenFolderButtonStyle();
            txtContentSearch.ApplaytxtboxSearchStyle();
            dgvContents.ApplayDGVStyle();

            btnAddContent.Click += btnAddContent_Click;
            btnOpenFolder.Click += btnOpenFolder_Click;

            txtContentSearch.TextChanged += txtContentSearch_TextChanged;

            dgvContents.CellDoubleClick += dgvContents_CellDoubleClick;

            LoadContents();
        }

        public void LoadContents(string searchText = "")
        {
            try
            {
                using var db = new AppDbContext();

                var query =
                    from content in db.Contents
                    join producer in db.ContentProducers
                        on content.ContentProducerId equals producer.Id
                    join mainTopic in db.MainTopics
                        on content.MainTopicId equals mainTopic.Id
                    join subTopic in db.SubTopics
                        on content.SubTopicId equals subTopic.Id into subTopics
                    from subTopic in subTopics.DefaultIfEmpty()
                    select new
                    {
                        content.Id,
                        content.Code,
                        content.ContentDate,
                        content.Title,
                        ContentProducer = producer.FullName,
                        content.StoragePath,
                        MainTopic = mainTopic.Title,
                        SubTopic = subTopic != null ? subTopic.Title : "",
                        content.Description
                    };

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x =>
                        x.Title.Contains(searchText) ||
                        x.ContentProducer.Contains(searchText) ||
                        x.MainTopic.Contains(searchText) ||
                        x.SubTopic.Contains(searchText));
                }

                var contents = query
                    .OrderByDescending(x => x.ContentDate)
                    .ThenByDescending(x => x.Id)
                    .ToList();

                dgvContents.AutoGenerateColumns = true;
                dgvContents.DataSource = contents;

                if (dgvContents.Columns["Id"] != null)
                {
                    dgvContents.Columns["Id"].Visible = false;
                    dgvContents.Columns["StoragePath"].Visible = false;
                }

                SetColumnHeader("Code", "کد", 55);
                SetColumnHeader("ContentDate", "تاریخ", 85);
                SetColumnHeader("ContentProducer", "تهیه‌کننده محتوا", 105);
                SetColumnHeader("Title", "عنوان", 195);
                SetColumnHeader("MainTopic", "موضوع اصلی", 100);
                SetColumnHeader("SubTopic", "موضوع فرعی", 100);
                SetColumnHeader("Description", "توضیحات", 145);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت فهرست محتواها:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetColumnHeader(string columnName, string headerText, int width)
        {
            if (dgvContents.Columns[columnName] == null)
                return;

            var column = dgvContents.Columns[columnName];

            if (column.HeaderText == "ContentDate")
                dgvContents.Columns[columnName].DefaultCellStyle.Format = "yyyy/MM/dd";

            column.HeaderText = headerText;

            if (width > 0)
                dgvContents.Columns[columnName].FillWeight = width;
                //dgvContents.Columns[columnName].Width = width;
        }

        public void RefreshContents()
        {
            LoadContents(txtContentSearch.Text.Trim());
        }

        private void btnAddContent_Click(object? sender, EventArgs e)
        {
            using var db = new AppDbContext();

            var contentproducer = db.ContentProducers.FirstOrDefault(x => x.Id == 1);
            var topic = db.MainTopics.FirstOrDefault(x => x.Id == 1);

            if (contentproducer == null && topic == null)
            {
                MessageBox.Show(
                    "ابتدا تهیه کنندگان محتوا و موضوعات را تعریف کنید .",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            else if (contentproducer == null && topic != null)
            {
                MessageBox.Show(
                    "ابتدا تهیه کنندگان محتوا را تعریف کنید .",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            else if (contentproducer != null && topic == null)
            {
                MessageBox.Show(
                    "ابتدا موضوعات را تعریف کنید .",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            AddContentRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnOpenFolder_Click(object? sender, EventArgs e)
        {
            if (dgvContents.CurrentRow == null)
            {
                MessageBox.Show("ابتدا یک محتوا را انتخاب کنید.");
                return;
            }

            string path = Convert.ToString(
                dgvContents.CurrentRow.Cells["StoragePath"].Value) ?? "";

            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                MessageBox.Show("پوشه‌ای برای این محتوا ایجاد نشده است.");
                return;
            }

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
        }

        private void txtContentSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadContents(txtContentSearch.Text.Trim());
        }

        private void dgvContents_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvContents.Rows[e.RowIndex].Cells["Id"].Value == null)
                return;

            int contentId = Convert.ToInt32(
                dgvContents.Rows[e.RowIndex].Cells["Id"].Value);

            EditContentRequested?.Invoke(contentId);
        }
    }
}
