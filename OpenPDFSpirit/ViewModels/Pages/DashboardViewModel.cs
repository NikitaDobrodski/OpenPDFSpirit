using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using OpenPDFSpirit.Models;
using OpenPDFSpirit.Services;
using OpenPDFSpirit.Views.Pages;
using System.Collections.ObjectModel;
using System.IO;
using Wpf.Ui;

namespace OpenPDFSpirit.ViewModels.Pages
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly INavigationService _navigation;

        [ObservableProperty]
        private ObservableCollection<Book> _books = [];

        [ObservableProperty]
        private bool _isLibraryEmpty = true;

        public DashboardViewModel(DatabaseService db, INavigationService navigation)
        {
            _db = db;
            _navigation = navigation;
            _ = LoadBooksAsync();
        }

        private async Task LoadBooksAsync()
        {
            var books = await _db.GetAllBooksAsync();
            Books = new ObservableCollection<Book>(books);
            IsLibraryEmpty = Books.Count == 0;
        }

        [RelayCommand]
        private async Task AddBookAsync()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите книгу",
                Filter = "Книги (*.pdf;*.epub)|*.pdf;*.epub|PDF файлы (*.pdf)|*.pdf|EPUB файлы (*.epub)|*.epub",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true)
                return;

            foreach (var path in dialog.FileNames)
            {
                var existing = await _db.GetBookByPathAsync(path);
                if (existing is not null)
                    continue;

                var book = new Book
                {
                    FilePath = path,
                    Title = Path.GetFileNameWithoutExtension(path),
                    Author = "Неизвестен",
                    Format = Path.GetExtension(path).TrimStart('.').ToUpper(),
                    AddedAt = DateTime.Now,
                    LastOpenedAt = DateTime.Now
                };

                await _db.SaveBookAsync(book);
                Books.Add(book);
            }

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