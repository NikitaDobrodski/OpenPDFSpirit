using OpenPDFSpirit.Models;
using System.IO;
using System.Xml.Linq;
using UglyToad.PdfPig;
using VersOne.Epub;

namespace OpenPDFSpirit.Services
{
    /// <summary>
    /// Сервис для извлечения метаданных из книг
    /// </summary>
    public class BookMetadataService
    {
        /// <summary>
        /// Извлечение метаданных
        /// </summary>
        public Book ExtractMetadata(string filePath)
        {
            var book = new Book
            {
                FilePath = filePath,
                Format = Path.GetExtension(filePath).TrimStart('.').ToUpper(),
                AddedAt = DateTime.Now,
                LastOpenedAt = DateTime.Now,
                Title = Path.GetFileNameWithoutExtension(filePath),
                Author = "Неизвестен"
            };

            try
            {
                switch (book.Format)
                {
                    case "PDF":
                        ExtractPdfMetadata(book);
                        break;
                    case "EPUB":
                        ExtractEpubMetadata(book);
                        break;
                    case "FB2":
                        ExtractFb2Metadata(book);
                        break;
                }
            }
            catch { }

            return book;
        }

        /// <summary>
        /// Извлечение метаданных из PDF
        /// </summary>
        private static void ExtractPdfMetadata(Book book)
        {
            using var pdf = PdfDocument.Open(book.FilePath);
            var info = pdf.Information;
            if (!string.IsNullOrWhiteSpace(info.Title))
                book.Title = info.Title.Trim();
            if (!string.IsNullOrWhiteSpace(info.Author))
                book.Author = info.Author.Trim();
        }

        /// <summary>
        /// Извлечение метаданных из EPUB
        /// </summary>
        private static void ExtractEpubMetadata(Book book)
        {
            using var epub = EpubReader.OpenBook(book.FilePath);
            if (!string.IsNullOrWhiteSpace(epub.Title))
                book.Title = epub.Title.Trim();
            if (!string.IsNullOrWhiteSpace(epub.Author))
                book.Author = epub.Author.Trim();
        }

        /// <summary>
        /// Извлечение метаданных из FB2
        /// </summary>
        private static void ExtractFb2Metadata(Book book)
        {
            var doc = XDocument.Load(book.FilePath);
            var ns = doc.Root?.GetDefaultNamespace() ?? XNamespace.None;
            var titleInfo = doc.Root
                ?.Element(ns + "description")
                ?.Element(ns + "title-info");

            if (titleInfo is null) return;

            var title = titleInfo.Element(ns + "book-title")?.Value?.Trim();
            if (!string.IsNullOrWhiteSpace(title))
                book.Title = title;

            var author = titleInfo.Element(ns + "author");
            if (author is not null)
            {
                var first = author.Element(ns + "first-name")?.Value?.Trim() ?? "";
                var last = author.Element(ns + "last-name")?.Value?.Trim() ?? "";
                var full = $"{first} {last}".Trim();
                if (!string.IsNullOrWhiteSpace(full))
                    book.Author = full;
            }
        }
    }
}
