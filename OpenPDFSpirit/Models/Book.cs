using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System.IO;

namespace OpenPDFSpirit.Models;

public partial class Book : ObservableObject
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty; // "PDF" or "EPUB"
    public DateTime AddedAt { get; set; }
    public DateTime LastOpenedAt { get; set; }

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
