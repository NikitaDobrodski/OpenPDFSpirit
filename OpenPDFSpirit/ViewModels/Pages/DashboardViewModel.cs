using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using OpenPDFSpirit.Models;
using OpenPDFSpirit.Services;
using OpenPDFSpirit.Views.Pages;
using System.Collections.ObjectModel;
using System.IO;
using Wpf.Ui;

namespace OpenPDFSpirit.ViewModels.Pages
{
    public enum SortMode { Title, Author, AddedAt, LastOpenedAt }

    public partial class DashboardViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly INavigationService _navigation;
        private readonly BookMetadataService _metadata;
        private readonly CoverService _covers;

        [ObservableProperty]
        private ObservableCollection<Book> _books = [];

        [ObservableProperty]
        private bool _isLibraryEmpty = true;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private SortMode _currentSort = SortMode.Title;

        public DashboardViewModel(DatabaseService db, INavigationService navigation, BookMetadataService metadata, CoverService covers)
        {
            _db = db;
            _navigation = navigation;
            _metadata = metadata;
            _covers = covers;
            _ = LoadBooksAsync();
        }

        private async Task LoadBooksAsync()
        {
            var books = await _db.GetAllBooksAsync();
            Books = new ObservableCollection<Book>(books);
            IsLibraryEmpty = Books.Count == 0;
            _ = GenerateCoversAsync();
        }

        private async Task GenerateCoversAsync()
        {
            foreach (var book in Books.ToList())
            {
                var path = await _covers.GetOrCreateAsync(book);
                if (path is not null && book.CoverPath != path)
                {
                    book.CoverPath = path;
                    await _db.SaveBookAsync(book);
                }
            }
        }

        [RelayCommand]
        private async Task AddBookAsync()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Выберите книгу",
                Filter = "Книги (*.pdf;*.epub;*.fb2;*.txt)|*.pdf;*.epub;*.fb2;*.txt|PDF (*.pdf)|*.pdf|EPUB (*.epub)|*.epub|FB2 (*.fb2)|*.fb2|TXT (*.txt)|*.txt",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true)
                return;

            foreach (var path in dialog.FileNames)
            {
                var existing = await _db.GetBookByPathAsync(path);
                if (existing is not null)
                    continue;

                var book = _metadata.ExtractMetadata(path);
                await _db.SaveBookAsync(book);

                var coverPath = await _covers.GetOrCreateAsync(book);
                if (coverPath is not null)
                {
                    book.CoverPath = coverPath;
                    await _db.SaveBookAsync(book);
                }

                Books.Add(book);
            }

            IsLibraryEmpty = Books.Count == 0;
        }

        [RelayCommand]
        private async Task AddFolderAsync()
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Выберите папку с книгами",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                return;

            var files = Directory.GetFiles(dialog.SelectedPath, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".epub", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".fb2", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var path in files)
            {
                var existing = await _db.GetBookByPathAsync(path);
                if (existing is not null) continue;

                var book = _metadata.ExtractMetadata(path);
                await _db.SaveBookAsync(book);

                var coverPath = await _covers.GetOrCreateAsync(book);
                if (coverPath is not null)
                {
                    book.CoverPath = coverPath;
                    await _db.SaveBookAsync(book);
                }

                Books.Add(book);
            }

            IsLibraryEmpty = Books.Count == 0;
        }

        public async Task DeleteBookAsync(Book book)
        {
            await _db.DeleteBookAsync(book);
            Books.Remove(book);
            IsLibraryEmpty = Books.Count == 0;
        }

        [RelayCommand]
        private async Task OpenBookAsync(Book book)
        {
            var readerVm = App.Services.GetRequiredService<ReaderViewModel>();
            await readerVm.OpenBookAsync(book);
            _navigation.Navigate(typeof(ReaderPage));
        }
    }
}
