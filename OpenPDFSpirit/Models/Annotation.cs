using SQLite;

namespace OpenPDFSpirit.Models;

public class Annotation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int BookId { get; set; }
    public int Page { get; set; }
    public string SelectedText { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string Color { get; set; } = "#FFFF00";
    public DateTime CreatedAt { get; set; }
}