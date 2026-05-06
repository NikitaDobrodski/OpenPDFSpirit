using SQLite;

namespace OpenPDFSpirit.Models;

public class ReadingProgress
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; } // Идентификатор записи о прогрессе чтения
    public int BookId { get; set; } // Идентификатор книги
    public int CurrentPage { get; set; } // Текущая страница, на которой находится пользователь
    public int TotalPages { get; set; } // Общее количество страниц в книге
    public double ScrollPosition { get; set; } // Позиция прокрутки (например, процент от общей высоты страницы)
    public DateTime LastReadAt { get; set; } // Дата и время последнего чтения книги
}