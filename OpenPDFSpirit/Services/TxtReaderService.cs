using System.IO;
using System.Net;
using System.Text;

namespace OpenPDFSpirit.Services
{
    public class TxtReaderService
    {
        private readonly SettingsService _settings;
        private string _content = string.Empty;

        public TxtReaderService(SettingsService settings)
        {
            _settings = settings;
        }

        public bool Open(string filePath)
        {
            try
            {
                _content = File.ReadAllText(filePath, DetectEncoding(filePath));
                return true;
            }
            catch { return false; }
        }

        public string GetHtml()
        {
            var paragraphs = _content
                .Replace("\r\n", "\n")
                .Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

            var sb = new StringBuilder();
            foreach (var para in paragraphs)
            {
                var encoded = WebUtility.HtmlEncode(para.Trim()).Replace("\n", "<br/>");
                if (!string.IsNullOrWhiteSpace(encoded))
                    sb.Append($"<p>{encoded}</p>");
            }

            var family = _settings.EpubFontFamily;
            var size = _settings.EpubFontSize;

            return $$"""
                <html>
                <head><meta charset="utf-8"/>
                <style>
                body { font-family: '{{family}}', serif; font-size: {{size}}px; line-height: 1.7;
                       max-width: 750px; margin: 40px auto; padding: 0 24px;
                       color: #e0e0e0; background: #1e1e1e; }
                p { margin: 0.4em 0; text-indent: 1.5em; }
                </style></head>
                <body>{{sb}}</body>
                </html>
                """;
        }

        private static Encoding DetectEncoding(string filePath)
        {
            var bom = new byte[4];
            using var fs = File.OpenRead(filePath);
            fs.Read(bom, 0, 4);

            if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF) return Encoding.UTF8;
            if (bom[0] == 0xFF && bom[1] == 0xFE) return Encoding.Unicode;
            if (bom[0] == 0xFE && bom[1] == 0xFF) return Encoding.BigEndianUnicode;

            // Пробуем UTF-8, при ошибке — Windows-1251 (для русских текстов)
            try
            {
                var bytes = File.ReadAllBytes(filePath);
                new UTF8Encoding(false, true).GetString(bytes);
                return Encoding.UTF8;
            }
            catch
            {
                return Encoding.GetEncoding(1251);
            }
        }
    }
}
