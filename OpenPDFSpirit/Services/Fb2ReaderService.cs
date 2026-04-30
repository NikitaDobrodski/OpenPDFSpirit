using OpenPDFSpirit.Services;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Linq;

namespace OpenPDFSpirit.Services
{
    public class Fb2ReaderService
    {
        private static readonly XNamespace XLink = "http://www.w3.org/1999/xlink";

        private readonly SettingsService _settings;
        private List<XElement> _sections = [];
        private Dictionary<string, string> _images = []; // id → data URI
        private XNamespace _ns = XNamespace.None;
        private int _current = 0;

        public int TotalChapters => _sections.Count;
        public int CurrentChapter => _current;

        public Fb2ReaderService(SettingsService settings)
        {
            _settings = settings;
        }

        public bool Open(string filePath)
        {
            try
            {
                var doc = XDocument.Load(filePath);
                var root = doc.Root;
                if (root is null) return false;

                _ns = root.GetDefaultNamespace();
                _images.Clear();

                foreach (var binary in root.Elements(_ns + "binary"))
                {
                    var id = binary.Attribute("id")?.Value;
                    var contentType = binary.Attribute("content-type")?.Value ?? "image/jpeg";
                    var content = binary.Value?.Trim();
                    if (id != null && content != null)
                        _images[id] = $"data:{contentType};base64,{content}";
                }

                _sections = [];
                foreach (var body in root.Elements(_ns + "body"))
                {
                    var sects = body.Elements(_ns + "section").ToList();
                    _sections.AddRange(sects.Count > 0 ? sects : [body]);
                }

                if (_sections.Count == 0 && root != null)
                    _sections = [root];

                _current = 0;
                return true;
            }
            catch { return false; }
        }

        public string? GetCurrentChapterHtml()
        {
            if (_sections.Count == 0) return null;
            return WrapHtml(ConvertElement(_sections[_current]));
        }

        public string? GoNext()
        {
            if (_current < _sections.Count - 1) _current++;
            return GetCurrentChapterHtml();
        }

        public string? GoPrev()
        {
            if (_current > 0) _current--;
            return GetCurrentChapterHtml();
        }

        public string? GoTo(int chapter)
        {
            _current = Math.Clamp(chapter, 0, _sections.Count - 1);
            return GetCurrentChapterHtml();
        }

        private string ConvertElement(XElement el)
        {
            return el.Name.LocalName switch
            {
                "section" => $"<div class=\"section\">{ConvertChildren(el)}</div>",
                "title"   => $"<h2>{ConvertChildren(el)}</h2>",
                "subtitle" => $"<h3>{ConvertChildren(el)}</h3>",
                "p"       => $"<p>{ConvertChildren(el)}</p>",
                "empty-line" => "<br/>",
                "emphasis" => $"<em>{ConvertChildren(el)}</em>",
                "strong"  => $"<strong>{ConvertChildren(el)}</strong>",
                "epigraph" => $"<blockquote class=\"epigraph\">{ConvertChildren(el)}</blockquote>",
                "poem"    => $"<div class=\"poem\">{ConvertChildren(el)}</div>",
                "stanza"  => $"<div class=\"stanza\">{ConvertChildren(el)}</div>",
                "v"       => $"<div class=\"verse\">{ConvertChildren(el)}</div>",
                "cite"    => $"<blockquote>{ConvertChildren(el)}</blockquote>",
                "text-author" => $"<p class=\"text-author\">{ConvertChildren(el)}</p>",
                "image"   => ConvertImage(el),
                "a"       => ConvertLink(el),
                _         => ConvertChildren(el)
            };
        }

        private string ConvertChildren(XElement el)
        {
            var sb = new StringBuilder();
            foreach (var node in el.Nodes())
            {
                if (node is XText text)
                    sb.Append(WebUtility.HtmlEncode(text.Value));
                else if (node is XElement child)
                    sb.Append(ConvertElement(child));
            }
            return sb.ToString();
        }

        private string ConvertImage(XElement el)
        {
            var href = (el.Attribute(XLink + "href") ?? el.Attribute("href"))?.Value ?? "";
            var id = href.TrimStart('#');
            return _images.TryGetValue(id, out var uri)
                ? $"<img src=\"{uri}\" style=\"max-width:100%;\" />"
                : string.Empty;
        }

        private string ConvertLink(XElement el)
        {
            var href = (el.Attribute(XLink + "href") ?? el.Attribute("href"))?.Value ?? "#";
            return $"<a href=\"{href}\">{ConvertChildren(el)}</a>";
        }

        private string WrapHtml(string content)
        {
            var family = _settings.EpubFontFamily;
            var size = _settings.EpubFontSize;
            return $$"""
                <html>
                <head><meta charset="utf-8"/>
                <style>
                body { font-family: '{{family}}', serif; font-size: {{size}}px; line-height: 1.7;
                       max-width: 750px; margin: 40px auto; padding: 0 24px;
                       color: #e0e0e0; background: #1e1e1e; }
                h2 { font-size: 1.4em; margin: 1.5em 0 0.5em; }
                h3 { font-size: 1.15em; margin: 1em 0 0.3em; }
                p { margin: 0.4em 0; text-indent: 1.5em; }
                .epigraph { border-left: 3px solid #555; padding-left: 16px; color: #999; font-style: italic; margin: 1em 0; }
                .poem { margin: 1em 2em; }
                .verse { margin: 0.1em 0; }
                .text-author { text-align: right; color: #999; }
                img { max-width: 100%; display: block; margin: 1em auto; }
                a { color: #7cb4e8; }
                </style></head>
                <body>{{content}}</body>
                </html>
                """;
        }
    }
}
