using OpenPDFSpirit.Models;
using SQLite;
using System.IO;

namespace OpenPDFSpirit.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _db;

    public DatabaseService()
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OpenPDFSpirit",
            "library.db"
        );

        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<Book>();
        await _db.CreateTableAsync<Bookmark>();
        await _db.CreateTableAsync<Annotation>();
        await _db.CreateTableAsync<ReadingProgress>();
    }

    // ── Books ──────────────────────────────────────────────

    public Task<List<Book>> GetAllBooksAsync() =>
        _db.Table<Book>().OrderByDescending(b => b.LastOpenedAt).ToListAsync();

    public Task<Book?> GetBookByPathAsync(string path) =>
        _db.Table<Book>().Where(b => b.FilePath == path).FirstOrDefaultAsync();

    public Task<int> SaveBookAsync(Book book) =>
        book.Id == 0 ? _db.InsertAsync(book) : _db.UpdateAsync(book);

    public Task<int> DeleteBookAsync(Book book) =>
        _db.DeleteAsync(book);

    // ── Bookmarks ──────────────────────────────────────────

    public Task<List<Bookmark>> GetBookmarksAsync(int bookId) =>
        _db.Table<Bookmark>().Where(b => b.BookId == bookId).ToListAsync();

    public Task<int> SaveBookmarkAsync(Bookmark bookmark) =>
        bookmark.Id == 0 ? _db.InsertAsync(bookmark) : _db.UpdateAsync(bookmark);

    public Task<int> DeleteBookmarkAsync(Bookmark bookmark) =>
        _db.DeleteAsync(bookmark);

    // ── Annotations ────────────────────────────────────────

    public Task<List<Annotation>> GetAnnotationsAsync(int bookId) =>
        _db.Table<Annotation>().Where(a => a.BookId == bookId).ToListAsync();

    public Task<int> SaveAnnotationAsync(Annotation annotation) =>
        annotation.Id == 0 ? _db.InsertAsync(annotation) : _db.UpdateAsync(annotation);

    public Task<int> DeleteAnnotationAsync(Annotation annotation) =>
        _db.DeleteAsync(annotation);

    // ── Reading Progress ───────────────────────────────────

    public Task<ReadingProgress?> GetProgressAsync(int bookId) =>
        _db.Table<ReadingProgress>().Where(p => p.BookId == bookId).FirstOrDefaultAsync();

    public async Task SaveProgressAsync(ReadingProgress progress)
    {
        var existing = await GetProgressAsync(progress.BookId);
        if (existing is null)
            await _db.InsertAsync(progress);
        else
        {
            progress.Id = existing.Id;
            await _db.UpdateAsync(progress);
        }
    }
}