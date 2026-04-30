using System.IO;
using VersOne.Epub;

namespace OpenPDFSpirit.Services
{
    public class EpubReaderService
    {
        private readonly SettingsService _settings;
        private EpubBook? _book;
        private List<EpubLocalTextContentFile> _chapters = [];
        private int _currentChapter = 0;

        public int TotalChapters => _chapters.Count;
        public int CurrentChapter => _currentChapter;

        public EpubReaderService(SettingsService settings)
        {
            _settings = settings;
        }

        public bool Open(string filePath)
        {
            try
            {
                _book = EpubReader.ReadBook(filePath);
                _chapters = _book.ReadingOrder.ToList();
                _currentChapter = 0;
                return true;
            }
            catch { return false; }
        }

        public string? GetCurrentChapterHtml() =>
            _chapters.Count == 0 ? null : WrapHtml(_chapters[_currentChapter].Content);

        public string? GoNext()
        {
            if (_currentChapter < _chapters.Count - 1) _currentChapter++;
            return GetCurrentChapterHtml();
        }

        public string? GoPrev()
        {
            if (_currentChapter > 0) _currentChapter--;
            return GetCurrentChapterHtml();
        }

        public string? GoTo(int chapter)
        {
            _currentChapter = Math.Clamp(chapter, 0, _chapters.Count - 1);
            return GetCurrentChapterHtml();
        }

        private string BuildCss()
        {
            var family = _settings.EpubFontFamily;
            var size = _settings.EpubFontSize;
            return $"body {{ font-family: '{family}', serif; font-size: {size}px; line-height: 1.7; " +
                   "max-width: 750px; margin: 40px auto; padding: 0 24px; " +
                   "color: #e0e0e0; background: #1e1e1e; }} " +
                   "img { max-width: 100%; }";
        }

        private string WrapHtml(string? content)
        {
            if (string.IsNullOrEmpty(content)) return "<html><body></body></html>";

            if (_book is not null)
            {
                foreach (var image in _book.Content.Images.Local)
                {
                    var base64 = Convert.ToBase64String(image.Content);
                    var mime = GetMimeType(image.FilePath);
                    var dataUri = $"data:{mime};base64,{base64}";
                    var fileName = Path.GetFileName(image.FilePath);

                    content = content
                        .Replace("src=\"" + image.FilePath + "\"", "src=\"" + dataUri + "\"")
                        .Replace("src=\"" + fileName + "\"", "src=\"" + dataUri + "\"")
                        .Replace("src=\"../Images/" + fileName + "\"", "src=\"" + dataUri + "\"")
                        .Replace("src=\"../images/" + fileName + "\"", "src=\"" + dataUri + "\"");
                }
            }

            if (content.Contains("<html", StringComparison.OrdinalIgnoreCase))
                return InjectStyles(content);

            return $"<html><head><meta charset=\"utf-8\"/><style>{BuildCss()}</style></head>" +
                   $"<body>{content}</body></html>";
        }

        private string InjectStyles(string html)
        {
            var style = $"<style>{BuildCss()}</style>";

            if (html.Contains("</head>", StringComparison.OrdinalIgnoreCase))
                return html.Replace("</head>", style + "</head>",
                    StringComparison.OrdinalIgnoreCase);

            return html;
        }

        private static string GetMimeType(string filePath) =>
            Path.GetExtension(filePath).ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".svg" => "image/svg+xml",
                ".webp" => "image/webp",
                _ => "image/jpeg"
            };
    }
}