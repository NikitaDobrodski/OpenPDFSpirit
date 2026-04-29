using SQLite;

namespace OpenPDFSpirit.Models;

public class Bookmark
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int BookId { get; set; }
    public int Page { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}