using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System.IO;

namespace OpenPDFSpirit.Models;

/// <summary>
/// Файл модели книги, представляющий книгу в приложении.
/// </summary>
public partial class Book : ObservableObject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; } // Идентификатор книги
    public string FilePath { get; set; } = string.Empty; // Путь к файлу книги
    public string Title { get; set; } = string.Empty; // Название книги
    public string Author { get; set; } = string.Empty; // Автор книги
    public string Format { get; set; } = string.Empty; // Формат книги (например, PDF, EPUB)
    public DateTime AddedAt { get; set; } // Дата добавления книги
    public DateTime LastOpenedAt { get; set; } // Дата последнего открытия книги

    [ObservableProperty]
    private string? _coverPath;

    // Имя папки, в которой лежит файл — используется для группировки по "полкам"
    public string FolderName
    {
        get
        {
            var dir = Path.GetDirectoryName(FilePath);
            return string.IsNullOrEmpty(dir) ? "—" : Path.GetFileName(dir) ?? "—";
        }
    }
}
