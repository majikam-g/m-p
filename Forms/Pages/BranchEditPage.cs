using Chanel_Reports.Class;
using Chanel_Reports.Data;
using Chanel_Reports.Class.Styles;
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
using Chanel_Reports.Fonts;

namespace Chanel_Reports.Forms.Pages
{
    public partial class BranchEditPage : UserControl
    {
        public event EventHandler? CancelRequested;
        public event EventHandler? SaveCompleted;

        private readonly int? _branchId;

        public BranchEditPage(int? branchId = null)
        {
            InitializeComponent();

            this.Font = FontManager.Normal();
            branchEditHeaderPanel.ApplaypnlTitlesStyle2();
            branchContentPanel.ApplaypnlPageContentStyle();
            lblBranchTitle.ApplaylblAddEditStyle();
            btnSaveBranch.ApplayAddButtonOnlyStyle();

            _branchId = branchId;

            btnCancelBranch.Click += (s, e) =>
                CancelRequested?.Invoke(this, EventArgs.Empty);

            btnSaveBranch.Click += btnSaveBranch_Click;

            if (_branchId.HasValue)
                LoadBranchData(_branchId.Value);
            else
            {
                lblEditTitle.Text = "ثبت شعبه جدید";
                chkBranchIsActive.Checked = true;
            }

            lblEditTitle.ApplaylblTitleStyle2();
        }

        private void LoadBranchData(int branchId)
        {
            try
            {
                using var db = new AppDbContext();

                var branch = db.Branches
                    .FirstOrDefault(x => x.Id == branchId);

                if (branch == null)
                {
                    MessageBox.Show("شعبه موردنظر پیدا نشد.");
                    CancelRequested?.Invoke(this, EventArgs.Empty);
                    return;
                }

                lblEditTitle.Text = "ویرایش شعبه";
                txtBranchTitle.Text = branch.Title;
                chkBranchIsActive.Checked = branch.IsActive;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در بارگذاری شعبه:\n" + ex.Message);
            }
        }

        private void btnSaveBranch_Click(object? sender, EventArgs e)
        {
            string title = txtBranchTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("نام شعبه را وارد کنید.");
                txtBranchTitle.Focus();
                return;
            }

            try
            {
                using var db = new AppDbContext();
                using var transaction = db.Database.BeginTransaction();

                bool isNew = !_branchId.HasValue;

                bool duplicate = db.Branches.Any(x =>
                    x.Title == title &&
                    (!_branchId.HasValue || x.Id != _branchId.Value));

                if (duplicate)
                {
                    MessageBox.Show("این نام شعبه قبلاً ثبت شده است.");
                    txtBranchTitle.Focus();
                    return;
                }

                Branch branch;

                if (_branchId.HasValue)
                {
                    branch = db.Branches
                        .FirstOrDefault(x => x.Id == _branchId.Value)!;

                    if (branch == null)
                    {
                        MessageBox.Show("شعبه موردنظر پیدا نشد.");
                        return;
                    }
                }
                else
                {
                    branch = new Branch();
                    db.Branches.Add(branch);
                }

                branch.Title = title;
                branch.IsActive = chkBranchIsActive.Checked;

                db.SaveChanges();

                ActivityLogService.Log(
                    db,
                       ActivityEntityTypes.Branch,
                    branch.Id,
                    isNew,
                    $"شعبه «{branch.Title}»");

                transaction.Commit();

                SaveCompleted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در ذخیره شعبه:\n" + ex.Message,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // تغییر سایز چیدمان
        private void UpdateResponsiveLayout()
        {
            tlpBranch.SuspendLayout();
            tlpBranch.ColumnStyles.Clear();

            if (this.ClientSize.Width > 1366)
            {
                tlpBranch.ColumnCount = 3;
                tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            }
            else
            {
                tlpBranch.ColumnCount = 2;
                tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                tlpBranch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            }
            tlpBranch.ResumeLayout(true);
        }

        private void tlpBranch_Resize(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }
    }
}
