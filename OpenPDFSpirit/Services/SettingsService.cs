using System.IO;
using System.Text.Json;

namespace OpenPDFSpirit.Services
{
    public class SettingsService
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OpenPDFSpirit", "settings.json");

        public int EpubFontSize { get; set; } = 18;
        public string EpubFontFamily { get; set; } = "Georgia";
        public string Theme { get; set; } = "Light";

        public void Load()
        {
            try
            {
                if (!File.Exists(SettingsPath)) return;
                var data = JsonSerializer.Deserialize<SettingsData>(File.ReadAllText(SettingsPath));
                if (data is null) return;
                EpubFontSize = Math.Clamp(data.EpubFontSize, 10, 36);
                EpubFontFamily = data.EpubFontFamily;
                Theme = data.Theme;
            }
            catch { }
        }

        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(
                    new SettingsData(EpubFontSize, EpubFontFamily, Theme),
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch { }
        }

        private record SettingsData(int EpubFontSize, string EpubFontFamily, string Theme);
    }
}
