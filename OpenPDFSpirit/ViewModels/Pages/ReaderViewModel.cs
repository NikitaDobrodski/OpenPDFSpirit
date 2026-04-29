using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenPDFSpirit.Models;
using OpenPDFSpirit.Services;
using OpenPDFSpirit.Views.Pages;
using Wpf.Ui;

namespace OpenPDFSpirit.ViewModels.Pages
{
    public partial class ReaderViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly INavigationService _navigation;

        [ObservableProperty]
        private string _bookTitle = string.Empty;

        [ObservableProperty]
        private int _currentPage = 1;

        [ObservableProperty]
        private int _totalPages = 1;

        public Book? CurrentBook { get; private set; }

        public ReaderViewModel(DatabaseService db, INavigationService navigation)
        {
            _db = db;
            _navigation = navigation;
        }

        public async Task OpenBookAsync(Book book)
        {
            CurrentBook = book;
            BookTitle = book.Title;

            var progress = await _db.GetProgressAsync(book.Id);
            CurrentPage = progress?.CurrentPage ?? 1;
            TotalPages = progress?.TotalPages ?? 1;

            book.LastOpenedAt = DateTime.Now;
            await _db.SaveBookAsync(book);
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigation.Navigate(typeof(DashboardPage));
        }

        [RelayCommand]
        private async Task AddBookmarkAsync()
        {
            if (CurrentBook is null) return;

            var bookmark = new Bookmark
            {
                BookId = CurrentBook.Id,
                Page = CurrentPage,
                Label = $"Страница {CurrentPage}",
                CreatedAt = DateTime.Now
            };

            await _db.SaveBookmarkAsync(bookmark);
        }

        [RelayCommand]
        private void PrevPage()
        {
            if (CurrentPage > 1)
                CurrentPage--;
        }

        [RelayCommand]
        private void NextPage()
        {
            if (CurrentPage < TotalPages)
                CurrentPage++;
        }
    }
}