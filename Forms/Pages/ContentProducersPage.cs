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
    public partial class ContentProducersPage : UserControl
    {
        public event Action<int?>? EditProducerRequested;

        public ContentProducersPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            producerHeaderPanel.ApplaypnlTitlesStyle();
            lblProducerPageTitle.ApplaylblTitleStyle();
            lblProducerPageDescription.ApplaylblDescriptionTitleStyle();
            producerToolbar.ApplaypnlToolbarStyle();
            btnAddProducer.ApplayAddButtonStyle();
            btnOpenFolder.ApplayOpenFolderButtonStyle();
            txtProducerSearch.ApplaytxtboxSearchStyle();
            dgvProducers.ApplayDGVStyle();

            btnAddProducer.Click += btnAddProducer_Click;
            txtProducerSearch.KeyDown += txtProducerSearch_KeyDown;
            dgvProducers.CellDoubleClick += dgvProducers_CellDoubleClick;
            txtProducerSearch.TextChanged += txtProducerSearch_TextChanged;
            btnOpenFolder.Click += btnOpenFolder_Click;

            LoadProducers();
        }

        // دریافت فهرست تهیه‌کنندگان
        public void LoadProducers(string searchText = "")
        {
            try
            {
                using var db = new AppDbContext();

                var query = db.ContentProducers.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x => x.FullName.Contains(searchText));
                }

                var producers = query
                    .OrderBy(x => x.FullName)
                    .Select(x => new
                    {
                        x.Id,
                        x.FullName,
                        x.FolderPath,
                        Status = x.IsActive ? "فعال" : "غیرفعال"
                    })
                    .ToList();

                dgvProducers.DataSource = producers;

                dgvProducers.Columns["Id"].HeaderText = "کد";
                dgvProducers.Columns["FullName"].HeaderText = "نام تهیه‌کننده";
                dgvProducers.Columns["Status"].HeaderText = "وضعیت";

                dgvProducers.Columns["Id"].Visible = false;
                dgvProducers.Columns["FolderPath"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت فهرست تهیه‌کنندگان:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void RefreshProducers()
        {
            LoadProducers(txtProducerSearch.Text.Trim());
        }

        private void txtProducerSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadProducers(txtProducerSearch.Text);
                e.SuppressKeyPress = true;
            }
        }

        private void txtProducerSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadProducers(txtProducerSearch.Text.Trim());
        }

        private void btnAddProducer_Click(object? sender, EventArgs e)
        {
            EditProducerRequested?.Invoke(null);
        }

        private void btnOpenFolder_Click(object? sender, EventArgs e)
        {
            if (dgvProducers.CurrentRow == null)
            {
                MessageBox.Show("ابتدا یک شخص را از جدول انتخاب کنید.");
                return;
            }

            string folderPath = Convert.ToString(
                dgvProducers.CurrentRow.Cells["FolderPath"].Value) ?? "";

            if (string.IsNullOrWhiteSpace(folderPath) ||
                !Directory.Exists(folderPath))
            {
                MessageBox.Show("پوشه‌ای برای این شخص ایجاد نشده است.");
                return;
            }

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = folderPath,
                    UseShellExecute = true
                });
        }

        private void dgvProducers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int producerId = Convert.ToInt32(
                dgvProducers.Rows[e.RowIndex].Cells["Id"].Value);

            EditProducerRequested?.Invoke(producerId);
        }
    }
}
