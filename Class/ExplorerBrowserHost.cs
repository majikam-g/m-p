using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Chanel_Reports.Forms;

namespace Chanel_Reports.Class
{
    public class ExplorerBrowserHost : Control
    {
        private const uint EBO_SHOWFRAMES = 0x00000002;

        private static readonly Guid ExplorerBrowserClsid =
            new Guid("71F96385-DDD6-48D3-A0C1-AE06E8B055FB");

        private IExplorerBrowser? _browser;
        private bool _initialized;
        private string _initialFolder = string.Empty;

        public ExplorerBrowserHost()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint,
                false);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string InitialFolder
        {
            get => _initialFolder;
            set
            {
                _initialFolder = value;

                if (_initialized &&
                    !string.IsNullOrWhiteSpace(value))
                {
                    BrowseToFolder(value);
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
                return;

            try
            {
                Type explorerType =
                    Type.GetTypeFromCLSID(
                        ExplorerBrowserClsid,
                        true)!;

                _browser = (IExplorerBrowser)
                    Activator.CreateInstance(explorerType)!;

                RECT rect = new RECT
                {
                    Left = 0,
                    Top = 0,
                    Right = ClientSize.Width,
                    Bottom = ClientSize.Height
                };

                Marshal.ThrowExceptionForHR(
                    _browser.Initialize(
                        Handle,
                        ref rect,
                        IntPtr.Zero));

                _initialized = true;

                Marshal.ThrowExceptionForHR(
                    _browser.SetOptions(EBO_SHOWFRAMES));

                if (!string.IsNullOrWhiteSpace(_initialFolder))
                    BrowseToFolder(_initialFolder);
            }
            catch
            {
                ReleaseBrowser();
                throw;
            }
        }

        public void BrowseToFolder(string folderPath)
        {
            if (!_initialized || _browser == null)
                throw new InvalidOperationException(
                    "Explorer هنوز مقداردهی اولیه نشده است.");

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException(
                    $"پوشه موردنظر پیدا نشد:\n{folderPath}");

            IntPtr pidl = IntPtr.Zero;

            try
            {
                uint attributes = 0;

                Marshal.ThrowExceptionForHR(
                    SHParseDisplayName(
                        folderPath,
                        IntPtr.Zero,
                        out pidl,
                        0,
                        out attributes));

                Marshal.ThrowExceptionForHR(
                    _browser.BrowseToIDList(pidl, 0));
            }
            finally
            {
                if (pidl != IntPtr.Zero)
                    Marshal.FreeCoTaskMem(pidl);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (!_initialized || _browser == null)
                return;

            RECT rect = new RECT
            {
                Left = 0,
                Top = 0,
                Right = ClientSize.Width,
                Bottom = ClientSize.Height
            };

            Marshal.ThrowExceptionForHR(
                _browser.SetRect(IntPtr.Zero, ref rect));
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            ReleaseBrowser();
            base.OnHandleDestroyed(e);
        }

        private void ReleaseBrowser()
        {
            if (_browser == null)
                return;

            try
            {
                if (_initialized)
                    _browser.Destroy();
            }
            finally
            {
                _initialized = false;

                if (Marshal.IsComObject(_browser))
                    Marshal.ReleaseComObject(_browser);

                _browser = null;
            }
        }

        [DllImport(
            "shell32.dll",
            CharSet = CharSet.Unicode,
            PreserveSig = true)]
        private static extern int SHParseDisplayName(
            string name,
            IntPtr bindingContext,
            out IntPtr itemIdList,
            uint attributesIn,
            out uint attributesOut);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [ComImport]
        [Guid("DFD3B6B5-C10C-4BE9-85F6-A66969F402F6")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IExplorerBrowser
        {
            [PreserveSig]
            int Initialize(
                IntPtr parentWindow,
                ref RECT rect,
                IntPtr folderSettings);

            [PreserveSig]
            int Destroy();

            [PreserveSig]
            int SetRect(
                IntPtr deferredWindowPosition,
                ref RECT rect);

            [PreserveSig]
            int SetPropertyBag(
                [MarshalAs(UnmanagedType.LPWStr)] string propertyBag);

            [PreserveSig]
            int SetEmptyText(
                [MarshalAs(UnmanagedType.LPWStr)] string emptyText);

            [PreserveSig]
            int SetFolderSettings(IntPtr folderSettings);

            [PreserveSig]
            int Advise(IntPtr events, out uint cookie);

            [PreserveSig]
            int Unadvise(uint cookie);

            [PreserveSig]
            int SetOptions(uint options);

            [PreserveSig]
            int GetOptions(out uint options);

            [PreserveSig]
            int BrowseToIDList(IntPtr itemIdList, uint flags);

            [PreserveSig]
            int BrowseToObject(IntPtr shellObject, uint flags);

            [PreserveSig]
            int FillFromObject(IntPtr shellObject, uint flags);

            [PreserveSig]
            int RemoveAll();

            [PreserveSig]
            int GetCurrentView(
                ref Guid interfaceId,
                [MarshalAs(UnmanagedType.Interface)]
            out IFolderView view);
        }

        public string GetCurrentFolderPath()
        {
            if (!_initialized || _browser == null)
                throw new InvalidOperationException(
                    "Explorer آماده نیست.");

            Guid viewId = typeof(IFolderView).GUID;

            Marshal.ThrowExceptionForHR(
                _browser.GetCurrentView(ref viewId, out IFolderView view));

            try
            {
                Guid persistId = typeof(IPersistFolder2).GUID;

                Marshal.ThrowExceptionForHR(
                    view.GetFolder(ref persistId, out IPersistFolder2 folder));

                try
                {
                    Marshal.ThrowExceptionForHR(
                        folder.GetCurFolder(out IntPtr pidl));

                    try
                    {
                        var path = new System.Text.StringBuilder(32768);

                        if (!SHGetPathFromIDListW(pidl, path))
                            throw new IOException(
                                "دریافت مسیر پوشه فعلی ناموفق بود.");

                        return path.ToString();
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(pidl);
                    }
                }
                finally
                {
                    Marshal.ReleaseComObject(folder);
                }
            }
            finally
            {
                Marshal.ReleaseComObject(view);
            }
        }

        [DllImport(
    "shell32.dll",
    CharSet = CharSet.Unicode,
    EntryPoint = "SHGetPathFromIDListW")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SHGetPathFromIDListW(
    IntPtr pidl,
    System.Text.StringBuilder path);


        [ComImport]
        [Guid("CDE725B0-CCC9-4519-917E-325D72FAB4CE")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IFolderView
        {
            [PreserveSig]
            int GetCurrentViewMode(out uint mode);

            [PreserveSig]
            int SetCurrentViewMode(uint mode);

            [PreserveSig]
            int GetFolder(
                ref Guid interfaceId,
                [MarshalAs(UnmanagedType.Interface)]
        out IPersistFolder2 folder);
        }

        [ComImport]
        [Guid("1AC3D9F0-175C-11D1-95BE-00609797EA4F")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPersistFolder2
        {
            [PreserveSig]
            int GetClassID(out Guid classId);

            [PreserveSig]
            int Initialize(IntPtr pidl);

            [PreserveSig]
            int GetCurFolder(out IntPtr pidl);
        }
    }
}

