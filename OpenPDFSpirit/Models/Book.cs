using SQLite;

namespace OpenPDFSpirit.Models;

public class Book
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty; // "PDF" or "EPUB"
    public DateTime AddedAt { get; set; }
    public DateTime LastOpenedAt { get; set; }
}
