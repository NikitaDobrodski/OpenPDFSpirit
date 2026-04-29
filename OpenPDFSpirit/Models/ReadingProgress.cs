using SQLite;

namespace OpenPDFSpirit.Models;

public class ReadingProgress
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int BookId { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public double ScrollPosition { get; set; }
    public DateTime LastReadAt { get; set; }
}