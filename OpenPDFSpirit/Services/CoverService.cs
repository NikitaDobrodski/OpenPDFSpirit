using OpenPDFSpirit.Models;
using System.IO;
using System.Xml.Linq;
using VersOne.Epub;
using Windows.Data.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;

namespace OpenPDFSpirit.Services
{
    /// <summary>
    /// Сервис для работы с обложками
    /// </summary>
    public class CoverService
    {

        /// <summary>
        /// Частный путь к папке, где хранятся обложки книг
        /// </summary>
        private static readonly string CoversDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OpenPDFSpirit", "covers");

        /// <summary>
        /// Конструктор
        /// </summary>
        public CoverService()
        {
            Directory.CreateDirectory(CoversDir);
        }

        /// <summary>
        ///     Получение обложки книги
        /// </summary>
        public async Task<string?> GetOrCreateAsync(Book book)
        {
            var coverPath = CoverFilePath(book.Id);
            if (File.Exists(coverPath))
                return coverPath;

            return book.Format switch
            {
                "PDF"  => await GeneratePdfCoverAsync(book.Id, book.FilePath),
                "EPUB" => GenerateEpubCover(book.Id, book.FilePath),
                "FB2"  => GenerateFb2Cover(book.Id, book.FilePath),
                _      => null
            };
        }

        /// <summary>
        ///     Получение пути к обложке
        /// </summary>
        private static string CoverFilePath(int bookId) =>
            Path.Combine(CoversDir, $"{bookId}.png");

        private static async Task<string?> GeneratePdfCoverAsync(int bookId, string filePath)
        {
            try
            {
                var storageFile = await StorageFile.GetFileFromPathAsync(filePath);
                var pdfDoc = await PdfDocument.LoadFromFileAsync(storageFile);
                if (pdfDoc.PageCount == 0) return null;

                var page = pdfDoc.GetPage(0);
                var options = new PdfPageRenderOptions { DestinationWidth = 360 };

                using var ras = new InMemoryRandomAccessStream();
                await page.RenderToStreamAsync(ras, options);

                var reader = new DataReader(ras.GetInputStreamAt(0));
                await reader.LoadAsync((uint)ras.Size);
                var bytes = new byte[ras.Size];
                reader.ReadBytes(bytes);

                var coverPath = CoverFilePath(bookId);
                await File.WriteAllBytesAsync(coverPath, bytes);
                return coverPath;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        ///     Извлечение обложки из EPUB
        /// </summary>
        private static string? GenerateEpubCover(int bookId, string filePath)
        {
            try
            {
                var epub = EpubReader.ReadBook(filePath);
                var cover = epub.CoverImage;
                if (cover is null || cover.Length == 0) return null;

                var coverPath = CoverFilePath(bookId);
                File.WriteAllBytes(coverPath, cover);
                return coverPath;
            }
            catch { return null; }
        }

        /// <summary>
        ///     Извлечение обложки из FB2
        /// </summary>
        private static string? GenerateFb2Cover(int bookId, string filePath)
        {
            try
            {
                XNamespace xlink = "http://www.w3.org/1999/xlink";
                var doc = XDocument.Load(filePath);
                var root = doc.Root;
                if (root is null) return null;

                var ns = root.GetDefaultNamespace();
                var coverHref = root
                    .Element(ns + "description")
                    ?.Element(ns + "title-info")
                    ?.Element(ns + "coverpage")
                    ?.Elements(ns + "image")
                    .FirstOrDefault()
                    ?.Attribute(xlink + "href")?.Value
                    ?.TrimStart('#');

                if (coverHref is null) return null;

                var binary = root.Elements(ns + "binary")
                    .FirstOrDefault(b => b.Attribute("id")?.Value == coverHref);

                var base64 = binary?.Value?.Trim();
                if (string.IsNullOrEmpty(base64)) return null;

                var bytes = Convert.FromBase64String(base64);
                var coverPath = CoverFilePath(bookId);
                File.WriteAllBytes(coverPath, bytes);
                return coverPath;
            }
            catch { return null; }
        }
    }
}
