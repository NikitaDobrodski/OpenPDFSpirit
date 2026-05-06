using SQLite;

namespace OpenPDFSpirit.Models;

public class Bookmark
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; } // Идентификатор закладки
    public int BookId { get; set; } // Идентификатор книги
    public int Page { get; set; } // Номер страницы
    public string Label { get; set; } = string.Empty; // Метка закладки
    public DateTime CreatedAt { get; set; } // Дата создания закладки
}