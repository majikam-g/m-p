using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Chanel_Reports.Class
{
    public class ComboBoxLiveSearch<T>
    {
        private int _filterVersion;
        private readonly ComboBox _comboBox;
        private readonly string _displayMember;
        private readonly string _valueMember;
        private readonly Func<T, string> _searchText;

        private List<T> _allItems = new();

        public bool IsUpdating { get; private set; }

        public ComboBoxLiveSearch(
            ComboBox comboBox,
            string displayMember,
            string valueMember,
            Func<T, string> searchText)
        {
            _comboBox = comboBox;
            _displayMember = displayMember;
            _valueMember = valueMember;
            _searchText = searchText;

            _comboBox.DropDownStyle = ComboBoxStyle.DropDown;
            _comboBox.AutoCompleteMode = AutoCompleteMode.None;
            _comboBox.AutoCompleteSource = AutoCompleteSource.None;

            _comboBox.TextUpdate += ComboBox_TextUpdate;
        }

        public void SetItems(IEnumerable<T> items)
        {
            _allItems = items.ToList();

            ApplyFilter(string.Empty, 0, false);
        }

        private void ComboBox_TextUpdate(object? sender, EventArgs e)
        {
            string searchText = _comboBox.Text;
            int selectionStart = _comboBox.SelectionStart;

            int version = ++_filterVersion;

            if (!_comboBox.IsHandleCreated || _comboBox.IsDisposed)
                return;

            _comboBox.BeginInvoke((Action)(() =>
            {
                if (_comboBox.IsDisposed ||
                    !_comboBox.IsHandleCreated ||
                    version != _filterVersion)
                    return;

                ApplyFilter(searchText, selectionStart, true);
            }));
        }

        private void ApplyFilter(
            string searchText,
            int selectionStart,
            bool openDropdown)
        {
            string normalizedSearch = Normalize(searchText);

            List<T> filteredItems =
                string.IsNullOrWhiteSpace(normalizedSearch)
                    ? _allItems.ToList()
                    : _allItems
                        .Where(item =>
                            Normalize(_searchText(item))
                                .Contains(normalizedSearch))
                        .ToList();

            IsUpdating = true;

            try
            {
                if (_comboBox.DroppedDown)
                    _comboBox.DroppedDown = false;

                _comboBox.BeginUpdate();

                try
                {
                    _comboBox.DataSource = null;

                    _comboBox.DisplayMember = _displayMember;
                    _comboBox.ValueMember = _valueMember;

                    _comboBox.DataSource = filteredItems;
                    _comboBox.SelectedIndex = -1;
                }
                finally
                {
                    _comboBox.EndUpdate();
                }

                // حفظ متن جست‌وجوی کاربر
                _comboBox.Text = searchText;

                _comboBox.SelectionStart = Math.Min(
                    selectionStart,
                    _comboBox.Text.Length);

                _comboBox.SelectionLength = 0;

                // نمایش نتایج بدون انتخاب خودکار
                if (openDropdown && filteredItems.Count > 0)
                {
                    _comboBox.DroppedDown = true;

                    // بازگرداندن متن جست‌وجو پس از باز شدن فهرست
                    _comboBox.SelectedIndex = -1;
                    _comboBox.Text = searchText;

                    _comboBox.SelectionStart = Math.Min(
                        selectionStart,
                        _comboBox.Text.Length);

                    _comboBox.SelectionLength = 0;
                }
            }
            finally
            {
                IsUpdating = false;
            }
        }
        private static string Normalize(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            var result = new StringBuilder(text.Length);

            foreach (char c in text)
            {
                switch (c)
                {
                    case 'ي':
                    case 'ى':
                        result.Append('ی');
                        break;

                    case 'ك':
                        result.Append('ک');
                        break;

                    case 'أ':
                    case 'إ':
                    case 'ٱ':
                    case 'آ':
                        result.Append('ا');
                        break;

                    case >= '۰' and <= '۹':
                        result.Append((char)('0' + c - '۰'));
                        break;

                    case >= '٠' and <= '٩':
                        result.Append((char)('0' + c - '٠'));
                        break;

                    default:
                        result.Append(char.ToLowerInvariant(c));
                        break;
                }
            }

            return result.ToString()
                .Replace("\u200c", "")
                .Trim();
        }
    }
}
