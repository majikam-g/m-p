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
    public partial class TopicsPage : UserControl
    {
        public event Action<bool, int?, int?>? EditTopicRequested;

        private bool _loadingMainTopics;

        public TopicsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            topicsHeaderPanel.ApplaypnlTitlesStyle();
            lblTopicsTitle.ApplaylblTitleStyle();
            lblTopicsDescription.ApplaylblDescriptionTitleStyle();
            btnAddMainTopic.ApplayAddButtonStyle();
            btnAddSubTopic.ApplayAddButtonStyle();
            txtMainTopicSearch.ApplaytxtboxSearchStyle2();
            txtSubTopicSearch.ApplaytxtboxSearchStyle2();
            dgvMainTopics.ApplayDGVStyle();
            dgvSubTopics.ApplayDGVStyle();

            btnAddMainTopic.Click += btnAddMainTopic_Click;
            btnAddSubTopic.Click += btnAddSubTopic_Click;

            txtMainTopicSearch.TextChanged += txtMainTopicSearch_TextChanged;
            txtSubTopicSearch.TextChanged += txtSubTopicSearch_TextChanged;

            dgvMainTopics.SelectionChanged += dgvMainTopics_SelectionChanged;
            dgvMainTopics.CellDoubleClick += dgvMainTopics_CellDoubleClick;
            dgvSubTopics.CellDoubleClick += dgvSubTopics_CellDoubleClick;
        }

        public void LoadTopics()
        {
            LoadMainTopics();
        }

        private int? SelectedMainTopicId
        {
            get
            {
                if (dgvMainTopics.CurrentRow == null)
                    return null;

                object? value =
                    dgvMainTopics.CurrentRow.Cells["Id"].Value;

                if (value == null)
                    return null;

                return Convert.ToInt32(value);
            }
        }

        private bool IsSelectedMainTopicActive()
        {
            if (dgvMainTopics.CurrentRow == null)
                return false;

            object? value =
                dgvMainTopics.CurrentRow.Cells["IsActive"].Value;

            return value != null && Convert.ToBoolean(value);
        }

        private void LoadMainTopics()
        {
            int? previousId = SelectedMainTopicId;

            try
            {
                using var db = new AppDbContext();

                string searchText = txtMainTopicSearch.Text.Trim();

                var query = db.MainTopics.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x =>
                        x.Title.Contains(searchText));
                }

                var topics = query
                    .OrderBy(x => x.Title)
                    .Select(x => new
                    {
                        x.Id,
                        x.Title,
                        x.IsActive,
                        Status = x.IsActive ? "فعال" : "غیرفعال"
                    })
                    .ToList();

                _loadingMainTopics = true;

                dgvMainTopics.DataSource = topics;

                ConfigureMainTopicsGrid();

                // حفظ موضوع انتخاب‌شده قبلی، در صورت باقی ماندن در نتایج جستجو
                bool previousTopicFound = false;

                if (previousId.HasValue)
                {
                    foreach (DataGridViewRow row in dgvMainTopics.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["Id"].Value)
                            == previousId.Value)
                        {
                            row.Selected = true;
                            dgvMainTopics.CurrentCell = row.Cells["Title"];
                            previousTopicFound = true;
                            break;
                        }
                    }
                }

                // اگر انتخاب قبلی وجود نداشت، اولین موضوع انتخاب می‌شود.
                if (!previousTopicFound && dgvMainTopics.Rows.Count > 0)
                {
                    dgvMainTopics.ClearSelection();

                    dgvMainTopics.Rows[0].Selected = true;
                    dgvMainTopics.CurrentCell =
                        dgvMainTopics.Rows[0].Cells["Title"];
                }

                _loadingMainTopics = false;

                UpdateSubTopicButton();

                LoadSubTopics();
            }
            catch (Exception ex)
            {
                _loadingMainTopics = false;

                MessageBox.Show(
                    "خطا در دریافت موضوعات اصلی:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureMainTopicsGrid()
        {
            if (dgvMainTopics.Columns["Id"] != null)
                dgvMainTopics.Columns["Id"].Visible = false;

            if (dgvMainTopics.Columns["IsActive"] != null)
                dgvMainTopics.Columns["IsActive"].Visible = false;

            if (dgvMainTopics.Columns["Title"] != null)
                dgvMainTopics.Columns["Title"].HeaderText = "موضوع اصلی";

            if (dgvMainTopics.Columns["Status"] != null)
                dgvMainTopics.Columns["Status"].HeaderText = "وضعیت";
        }

        private void LoadSubTopics()
        {
            int? mainTopicId = SelectedMainTopicId;

            if (!mainTopicId.HasValue)
            {
                dgvSubTopics.DataSource = null;
                UpdateSubTopicButton();
                return;
            }

            try
            {
                using var db = new AppDbContext();

                string searchText = txtSubTopicSearch.Text.Trim();

                var query = db.SubTopics
                    .Where(x => x.MainTopicId == mainTopicId.Value);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x =>
                        x.Title.Contains(searchText));
                }

                var topics = query
                    .OrderBy(x => x.Title)
                    .Select(x => new
                    {
                        x.Id,
                        x.Title,
                        x.IsActive,
                        Status = x.IsActive ? "فعال" : "غیرفعال"
                    })
                    .ToList();

                dgvSubTopics.DataSource = topics;

                if (dgvSubTopics.Columns["Id"] != null)
                    dgvSubTopics.Columns["Id"].Visible = false;

                if (dgvSubTopics.Columns["IsActive"] != null)
                    dgvSubTopics.Columns["IsActive"].Visible = false;

                if (dgvSubTopics.Columns["Title"] != null)
                    dgvSubTopics.Columns["Title"].HeaderText = "موضوع فرعی";

                if (dgvSubTopics.Columns["Status"] != null)
                    dgvSubTopics.Columns["Status"].HeaderText = "وضعیت";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت موضوعات فرعی:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            UpdateSubTopicButton();
        }

        private void UpdateSubTopicButton()
        {
            bool hasMainTopic = SelectedMainTopicId.HasValue;

            btnAddSubTopic.Enabled =
                hasMainTopic && IsSelectedMainTopicActive();
        }

        private void btnAddMainTopic_Click(object? sender, EventArgs e)
        {
            EditTopicRequested?.Invoke(false, null, null);
        }

        private void btnAddSubTopic_Click(object? sender, EventArgs e)
        {
            int? mainTopicId = SelectedMainTopicId;

            if (!mainTopicId.HasValue || !IsSelectedMainTopicActive())
                return;

            EditTopicRequested?.Invoke(true, null, mainTopicId);
        }

        private void txtMainTopicSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadMainTopics();
        }

        private void txtSubTopicSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadSubTopics();
        }

        private void dgvMainTopics_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loadingMainTopics)
                return;

            txtSubTopicSearch.Clear();

            LoadSubTopics();
        }

        private void dgvMainTopics_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int topicId = Convert.ToInt32(
                dgvMainTopics.Rows[e.RowIndex].Cells["Id"].Value);

            EditTopicRequested?.Invoke(false, topicId, null);
        }

        private void dgvSubTopics_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int? mainTopicId = SelectedMainTopicId;

            if (!mainTopicId.HasValue)
                return;

            int topicId = Convert.ToInt32(
                dgvSubTopics.Rows[e.RowIndex].Cells["Id"].Value);

            EditTopicRequested?.Invoke(true, topicId, mainTopicId);
        }
    }
}
