using SQLite;

namespace OpenPDFSpirit.Models;

public class Annotation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; } // Аннотация идентификатор
    public int BookId { get; set; } // Идентификатор книги
    public int Page { get; set; } // Номер страницы
    public string SelectedText { get; set; } = string.Empty; // Выделенный текст
    public string Note { get; set; } = string.Empty; // Заметка
    public string Color { get; set; } = "#FFFF00"; // Цвет выделения (по умолчанию желтый)
    public DateTime CreatedAt { get; set; } // Дата создания
}