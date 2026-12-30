using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chanel_Reports.Fonts
{

    public static class FontManager
    {
        private static readonly PrivateFontCollection _fonts = new();

        private static readonly Dictionary<string, Font> _fontCache = new();

        private static FontFamily? _normalFamily;
        private static FontFamily? _mediumFamily;
        private static FontFamily? _lightFamily;
        private static FontFamily? _thinFamily;
        private static FontFamily? _yekanFamily;

        private static bool _isLoaded;
        private static readonly object _lock = new();

        public static void LoadFonts()
        {
            if (_isLoaded)
                return;

            lock (_lock)
            {
                if (_isLoaded)
                    return;

                string fontsFolder = Path.Combine(
                    Application.StartupPath, "Fonts");

                string[] files =
                {
                "Shabnam-FD.ttf",
                "Shabnam-Medium-FD.ttf",
                "Shabnam-Light-FD.ttf",
                "Shabnam-Thin-FD.ttf",
                "BYekan.ttf"
            };

                try
                {
                    foreach (string file in files)
                    {
                        string path = Path.Combine(fontsFolder, file);

                        if (File.Exists(path))
                            _fonts.AddFontFile(path);
                        else
                            System.Diagnostics.Debug.WriteLine(
                                $"Font not found: {path}");
                    }

                    foreach (FontFamily family in _fonts.Families)
                    {
                        switch (family.Name)
                        {
                            case "Shabnam FD":
                                _normalFamily = family;
                                break;

                            case "Shabnam Medium FD":
                                _mediumFamily = family;
                                break;

                            case "Shabnam Light FD":
                                _lightFamily = family;
                                break;

                            case "Shabnam Thin FD":
                                _thinFamily = family;
                                break;

                            case "B Yekan":
                                _yekanFamily = family;
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Font loading error: {ex.Message}");
                }

                _isLoaded = true;
            }
        }

        private static Font CreateFont(FontFamily? family, float size, FontStyle style, string fontName)
        {
            LoadFonts();

            string key = $"{fontName}_{size}_{style}";

            lock (_lock)
            {
                if (_fontCache.TryGetValue(key, out Font? font))
                    return font;

                font = family != null
                    ? new Font(family, size, style)
                    : new Font("Tahoma", size, style);

                _fontCache.Add(key, font);

                return font;
            }
        }

        public static Font Thin(float size = 9f) =>CreateFont(_thinFamily, size, FontStyle.Regular, "Thin");

        public static Font Light(float size = 9f) =>CreateFont(_lightFamily, size, FontStyle.Regular, "Light");

        public static Font Normal(float size = 9f) => CreateFont(_normalFamily, size, FontStyle.Regular, "Normal");

        public static Font Medium(float size = 11f) => CreateFont(_mediumFamily, size, FontStyle.Regular, "Medium");

        public static Font Bold(float size = 9f) => CreateFont(_normalFamily, size, FontStyle.Bold, "Bold");

        public static Font Yekan(float size = 9f) => CreateFont(_yekanFamily, size, FontStyle.Regular, "Yekan");
    }

}
