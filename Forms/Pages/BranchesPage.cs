using Chanel_Reports.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Chanel_Reports.Class.Styles;
using Chanel_Reports.Fonts;

namespace Chanel_Reports.Forms.Pages
{
    public partial class BranchesPage : UserControl
    {
        public event EventHandler? AddBranchRequested;
        public event Action<int>? EditBranchRequested;

        public BranchesPage()
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            branchesHeaderPanel.ApplaypnlTitlesStyle();
            lblBranchesTitle.ApplaylblTitleStyle();
            lblBranchesDiscriptionTitle.ApplaylblDescriptionTitleStyle();
            branchesToolbarPanel.ApplaypnlToolbarStyle();
            btnAddBranch.ApplayAddButtonStyle();
            txtBranchSearch.ApplaytxtboxSearchStyle2();
            dgvBranches.ApplayDGVStyle();

            btnAddBranch.Click += (s, e) =>AddBranchRequested?.Invoke(this, EventArgs.Empty);

            txtBranchSearch.TextChanged += (s, e) =>LoadBranches(txtBranchSearch.Text.Trim());

            dgvBranches.CellDoubleClick +=dgvBranches_CellDoubleClick;

            LoadBranches();
        }

        public void LoadBranches(string searchText = "")
        {
            try
            {
                using var db = new AppDbContext();

                var query = db.Branches
                    .AsNoTracking()
                    .Select(x => new
                    {
                        x.Id,
                        x.Title,
                        Status = x.IsActive ? "فعال" : "غیرفعال"
                    });

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(x =>
                        x.Title.Contains(searchText));
                }

                dgvBranches.DataSource = query
                    .OrderBy(x => x.Title)
                    .ToList();

                dgvBranches.Columns["Id"].Visible = false;
                dgvBranches.Columns["Title"].HeaderText = "نام شعبه";
                dgvBranches.Columns["Status"].HeaderText = "وضعیت";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری شعب:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvBranches_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvBranches.Rows[e.RowIndex]
                .Cells["Id"].Value is int branchId)
            {
                EditBranchRequested?.Invoke(branchId);
            }
        }

        public void RefreshBranches()
        {
            LoadBranches(txtBranchSearch.Text.Trim());
        }
    }
}
