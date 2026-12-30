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
    public partial class ProductionsPage : UserControl
    {
        public event Action<int?>? EditProductionRequested;

        public ProductionsPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            productionsHeaderPanel.ApplaypnlTitlesStyle();
            lblProductionsTitle.ApplaylblTitleStyle();
            lblProductionsDescription.ApplaylblDescriptionTitleStyle();
            productionToolbar.ApplaypnlToolbarStyle();
            btnAddProduction.ApplayAddButtonStyle();
            btnOpenFolder.ApplayOpenFolderButtonStyle();
            txtProductionSearch.ApplaytxtboxSearchStyle();
            dgvProductions.ApplayDGVStyle();
            dgvProductions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            btnAddProduction.Click += btnAddProduction_Click;
            txtProductionSearch.TextChanged += txtProductionSearch_TextChanged;
            dgvProductions.CellDoubleClick += dgvProductions_CellDoubleClick;
            btnOpenFolder.Click += btnOpenFolder_Click;
        }

        public void LoadProductions(string searchText = "")
        {
            try
            {
                using var db = new AppDbContext();

                var query =
                    from production in db.Productions

                    join content in db.Contents
                        on production.ContentId equals (int?)content.Id into contents
                    from content in contents.DefaultIfEmpty()

                    join producer in db.Producers
                        on production.ProducerId equals producer.Id

                    join format in db.ProductionFormats
                        on production.ProductionFormatId equals format.Id

                    join mainTopic in db.MainTopics
                        on production.MainTopicId equals mainTopic.Id

                    join subTopic in db.SubTopics
                        on production.SubTopicId equals subTopic.Id into subTopics
                    from subTopic in subTopics.DefaultIfEmpty()

                    join collection in db.ProductionCollections
                        on production.ProductionCollectionId equals (int?)collection.Id into collections
                    from collection in collections.DefaultIfEmpty()

                    select new
                    {
                        production.Id,
                        Code = production.Code,
                        ProductionTitle = production.Title,
                        ContentTitle = content != null ? content.Title : "مستقل",
                        CollectionTitle = collection != null ? collection.Title : "-",
                        ProducerName = producer.FullName,
                        DeliveryDate = production.DeliveryDate,
                        FormatTitle = format.Title,
                        Quantity = production.Quantity,
                        MainTopic = mainTopic.Title,
                        SubTopic = subTopic != null ? subTopic.Title : "",
                        ProductionDate = production.ProductionDate,
                        Description = production.Description,
                        production.StoragePath
                    };

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x =>
                        x.ContentTitle.Contains(searchText) ||
                        x.ProductionTitle.Contains(searchText) ||
                        x.ProducerName.Contains(searchText) ||
                        x.FormatTitle.Contains(searchText));
                }

                var productions = query
                         .OrderByDescending(x => x.Id)
                         .ToList();

                dgvProductions.DataSource = productions;

                if (dgvProductions.Columns["Id"] != null)
                {
                    dgvProductions.Columns["Id"].Visible = false;
                    dgvProductions.Columns["StoragePath"].Visible = false;
                }

                SetColumnHeader("Code", "کد", 55);
                SetColumnHeader("ContentTitle", "عنوان محتوا", 175);
                SetColumnHeader("CollectionTitle", "عنوان مجموعه", 120);
                SetColumnHeader("ProductionTitle", "عنوان تولید", 195);
                SetColumnHeader("ProducerName", "تولیدکننده", 105);
                SetColumnHeader("DeliveryDate", "تاریخ تحویل به تولید", 96);
                SetColumnHeader("FormatTitle", "قالب تولید", 80);
                SetColumnHeader("Quantity", "تعداد/ثانیه", 65);
                SetColumnHeader("ProductionDate", "تاریخ تولید", 85);
                SetColumnHeader("MainTopic", "موضوع اصلی", 100);
                SetColumnHeader("SubTopic", "موضوع فرعی", 100);
                SetColumnHeader("Description", "توضیحات", 145);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در دریافت فهرست تولیدات:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetColumnHeader(string columnName, string headerText, int width)
        {
            if (dgvProductions.Columns[columnName] == null)
                return;

            var column = dgvProductions.Columns[columnName];

            if (column.HeaderText == "DeliveryDate" || column.HeaderText == "ProductionDate")
                dgvProductions.Columns[columnName].DefaultCellStyle.Format = "yyyy/MM/dd";

            column.HeaderText = headerText;

            if (width > 0)
                //dgvProductions.Columns[columnName].FillWeight = width;
                dgvProductions.Columns[columnName].Width = width;

        }

        public void RefreshProductions()
        {
            LoadProductions(txtProductionSearch.Text.Trim());
        }

        private void btnAddProduction_Click(object? sender, EventArgs e)
        {
            using var db = new AppDbContext();

            var producer = db.Producers.FirstOrDefault(x => x.Id == 1);
            var topic = db.MainTopics.FirstOrDefault(x => x.Id == 1);
            var format = db.ProductionFormats.FirstOrDefault(x => x.Id == 1);
            var branch = db.Branches.FirstOrDefault(x => x.Id == 1);

            if (producer == null || topic == null || format == null || branch == null)
            {
                MessageBox.Show(
                    "ابتدا تهیه کنندگان محتوا/موضوعات/قالب تولید/شعبه را تعریف کنید .",
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            EditProductionRequested?.Invoke(null);
        }

        private void txtProductionSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadProductions(txtProductionSearch.Text.Trim());
        }

        private void btnOpenFolder_Click(object? sender, EventArgs e)
        {
            if (dgvProductions.CurrentRow == null)
            {
                MessageBox.Show("ابتدا یک تولید را انتخاب کنید.");
                return;
            }

            string path = Convert.ToString(
                dgvProductions.CurrentRow.Cells["StoragePath"].Value) ?? "";

            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                MessageBox.Show("پوشه‌ای برای این تولید ایجاد نشده است.");
                return;
            }

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
        }

        private void dgvProductions_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProductions.Rows[e.RowIndex].Cells["Id"].Value == null)
                return;

            int productionId = Convert.ToInt32(
                dgvProductions.Rows[e.RowIndex].Cells["Id"].Value);

            EditProductionRequested?.Invoke(productionId);
        }
    }
}
