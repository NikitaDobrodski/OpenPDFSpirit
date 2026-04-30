using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenPDFSpirit.Models;
using OpenPDFSpirit.Services;
using OpenPDFSpirit.Views.Pages;
using System.Collections.ObjectModel;
using Wpf.Ui;

namespace OpenPDFSpirit.ViewModels.Pages
{
    public enum ReaderMode { Pdf, Epub, Fb2, Txt }
    public enum SidebarTab { Bookmarks, Annotations }

    public partial class ReaderViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly INavigationService _navigation;
        private readonly EpubReaderService _epub;
        private readonly Fb2ReaderService _fb2;
        private readonly TxtReaderService _txt;

        [ObservableProperty] private string _bookTitle = string.Empty;
        [ObservableProperty] private int _currentPage = 1;
        [ObservableProperty] private int _totalPages = 1;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasChapters))]
        private ReaderMode _mode = ReaderMode.Pdf;

        // ── Sidebar ────────────────────────────────────────────
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsBookmarksTab))]
        [NotifyPropertyChangedFor(nameof(IsAnnotationsTab))]
        private SidebarTab _currentTab = SidebarTab.Bookmarks;

        public bool IsBookmarksTab => CurrentTab == SidebarTab.Bookmarks;
        public bool IsAnnotationsTab => CurrentTab == SidebarTab.Annotations;

        [ObservableProperty] private bool _isBookmarksPanelOpen = false;

        // ── Bookmarks ──────────────────────────────────────────
        [ObservableProperty] private ObservableCollection<Bookmark> _bookmarks = [];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsBookmarksNotEmpty))]
        private bool _isBookmarksEmpty = true;
        public bool IsBookmarksNotEmpty => !IsBookmarksEmpty;

        // ── Annotations ────────────────────────────────────────
        [ObservableProperty] private ObservableCollection<Annotation> _annotations = [];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsAnnotationsNotEmpty))]
        private bool _isAnnotationsEmpty = true;
        public bool IsAnnotationsNotEmpty => !IsAnnotationsEmpty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasTextSelected))]
        [NotifyPropertyChangedFor(nameof(HasNoTextSelected))]
        private string _selectedText = string.Empty;
        public bool HasTextSelected => !string.IsNullOrEmpty(SelectedText);
        public bool HasNoTextSelected => string.IsNullOrEmpty(SelectedText);

        [ObservableProperty] private string _noteInput = string.Empty;

        // ── Computed ───────────────────────────────────────────
        public bool HasChapters => Mode is ReaderMode.Epub or ReaderMode.Fb2;
        public Book? CurrentBook { get; private set; }

        public event Action<string?>? PageHtmlChanged;
        public event Action<int>? PdfPageNavigationRequested;

        public ReaderViewModel(
            DatabaseService db,
            INavigationService navigation,
            EpubReaderService epub,
            Fb2ReaderService fb2,
            TxtReaderService txt)
        {
            _db = db;
            _navigation = navigation;
            _epub = epub;
            _fb2 = fb2;
            _txt = txt;
        }

        public async Task OpenBookAsync(Book book)
        {
            CurrentBook = book;
            BookTitle = book.Title;
            IsBookmarksPanelOpen = false;
            SelectedText = string.Empty;
            NoteInput = string.Empty;
            CurrentTab = SidebarTab.Bookmarks;

            Mode = book.Format switch
            {
                "EPUB" => ReaderMode.Epub,
                "FB2"  => ReaderMode.Fb2,
                "TXT"  => ReaderMode.Txt,
                _      => ReaderMode.Pdf
            };

            switch (Mode)
            {
                case ReaderMode.Epub:
                    _epub.Open(book.FilePath);
                    TotalPages = _epub.TotalChapters;
                    var epubProgress = await _db.GetProgressAsync(book.Id);
                    if (epubProgress is not null && epubProgress.CurrentPage >= 1 && epubProgress.CurrentPage <= TotalPages)
                    {
                        _epub.GoTo(epubProgress.CurrentPage - 1);
                        CurrentPage = epubProgress.CurrentPage;
                    }
                    else
                    {
                        CurrentPage = 1;
                    }
                    break;

                case ReaderMode.Fb2:
                    _fb2.Open(book.FilePath);
                    TotalPages = _fb2.TotalChapters;
                    var fb2Progress = await _db.GetProgressAsync(book.Id);
                    if (fb2Progress is not null && fb2Progress.CurrentPage >= 1 && fb2Progress.CurrentPage <= TotalPages)
                    {
                        _fb2.GoTo(fb2Progress.CurrentPage - 1);
                        CurrentPage = fb2Progress.CurrentPage;
                    }
                    else
                    {
                        CurrentPage = 1;
                    }
                    break;

                case ReaderMode.Txt:
                    _txt.Open(book.FilePath);
                    CurrentPage = 1;
                    TotalPages = 1;
                    break;

                default:
                    var pdfProgress = await _db.GetProgressAsync(book.Id);
                    CurrentPage = pdfProgress?.CurrentPage ?? 1;
                    TotalPages = pdfProgress?.TotalPages ?? 1;
                    break;
            }

            var bookmarkList = await _db.GetBookmarksAsync(book.Id);
            Bookmarks = new ObservableCollection<Bookmark>(bookmarkList.OrderBy(b => b.Page));
            IsBookmarksEmpty = Bookmarks.Count == 0;

            var annotationList = await _db.GetAnnotationsAsync(book.Id);
            Annotations = new ObservableCollection<Annotation>(annotationList.OrderByDescending(a => a.CreatedAt));
            IsAnnotationsEmpty = Annotations.Count == 0;

            book.LastOpenedAt = DateTime.Now;
            await _db.SaveBookAsync(book);
        }

        public string? GetCurrentHtml() => Mode switch
        {
            ReaderMode.Epub => _epub.GetCurrentChapterHtml(),
            ReaderMode.Fb2  => _fb2.GetCurrentChapterHtml(),
            ReaderMode.Txt  => _txt.GetHtml(),
            _               => null
        };

        private async Task SaveChapterProgressAsync()
        {
            if (CurrentBook is null || Mode is not (ReaderMode.Epub or ReaderMode.Fb2)) return;
            await _db.SaveProgressAsync(new ReadingProgress
            {
                BookId = CurrentBook.Id,
                CurrentPage = CurrentPage,
                TotalPages = TotalPages,
                LastReadAt = DateTime.Now
            });
        }

        // ── Sidebar commands ───────────────────────────────────

        [RelayCommand]
        private void SwitchTab(SidebarTab tab) => CurrentTab = tab;

        [RelayCommand]
        private void ToggleBookmarksPanel()
        {
            IsBookmarksPanelOpen = !IsBookmarksPanelOpen;
            if (IsBookmarksPanelOpen) CurrentTab = SidebarTab.Bookmarks;
        }

        // ── Bookmark commands ──────────────────────────────────

        [RelayCommand]
        private async Task AddBookmarkAsync()
        {
            if (CurrentBook is null) return;
            var label = HasChapters ? $"Глава {CurrentPage}" : $"Страница {CurrentPage}";
            var bookmark = new Bookmark
            {
                BookId = CurrentBook.Id,
                Page = CurrentPage,
                Label = label,
                CreatedAt = DateTime.Now
            };
            await _db.SaveBookmarkAsync(bookmark);
            Bookmarks.Add(bookmark);
            IsBookmarksEmpty = false;
            IsBookmarksPanelOpen = true;
            CurrentTab = SidebarTab.Bookmarks;
        }

        [RelayCommand]
        private async Task DeleteBookmarkAsync(Bookmark bookmark)
        {
            await _db.DeleteBookmarkAsync(bookmark);
            Bookmarks.Remove(bookmark);
            IsBookmarksEmpty = Bookmarks.Count == 0;
        }

        [RelayCommand]
        private async Task GoToBookmarkAsync(Bookmark bookmark)
        {
            CurrentPage = bookmark.Page;
            SelectedText = string.Empty;

            if (Mode is ReaderMode.Epub)
            {
                var html = _epub.GoTo(bookmark.Page - 1);
                PageHtmlChanged?.Invoke(html);
            }
            else if (Mode is ReaderMode.Fb2)
            {
                var html = _fb2.GoTo(bookmark.Page - 1);
                PageHtmlChanged?.Invoke(html);
            }
            else
            {
                PdfPageNavigationRequested?.Invoke(bookmark.Page);
            }

            await SaveChapterProgressAsync();
        }

        // ── Annotation commands ────────────────────────────────

        [RelayCommand]
        private async Task SaveAnnotationAsync()
        {
            if (CurrentBook is null || !HasTextSelected) return;
            var annotation = new Annotation
            {
                BookId = CurrentBook.Id,
                Page = CurrentPage,
                SelectedText = SelectedText,
                Note = NoteInput,
                Color = "#FFFF00",
                CreatedAt = DateTime.Now
            };
            await _db.SaveAnnotationAsync(annotation);
            Annotations.Insert(0, annotation);
            IsAnnotationsEmpty = false;
            SelectedText = string.Empty;
            NoteInput = string.Empty;
        }

        [RelayCommand]
        private async Task DeleteAnnotationAsync(Annotation annotation)
        {
            await _db.DeleteAnnotationAsync(annotation);
            Annotations.Remove(annotation);
            IsAnnotationsEmpty = Annotations.Count == 0;
        }

        // ── Navigation commands ────────────────────────────────

        [RelayCommand]
        private void GoBack() => _navigation.Navigate(typeof(DashboardPage));

        [RelayCommand]
        private async Task PrevPage()
        {
            SelectedText = string.Empty;
            string? html = null;
            switch (Mode)
            {
                case ReaderMode.Epub:
                    html = _epub.GoPrev();
                    CurrentPage = _epub.CurrentChapter + 1;
                    break;
                case ReaderMode.Fb2:
                    html = _fb2.GoPrev();
                    CurrentPage = _fb2.CurrentChapter + 1;
                    break;
                default:
                    if (CurrentPage > 1) CurrentPage--;
                    break;
            }
            if (html is not null) PageHtmlChanged?.Invoke(html);
            await SaveChapterProgressAsync();
        }

        [RelayCommand]
        private async Task NextPage()
        {
            SelectedText = string.Empty;
            string? html = null;
            switch (Mode)
            {
                case ReaderMode.Epub:
                    html = _epub.GoNext();
                    CurrentPage = _epub.CurrentChapter + 1;
                    break;
                case ReaderMode.Fb2:
                    html = _fb2.GoNext();
                    CurrentPage = _fb2.CurrentChapter + 1;
                    break;
                default:
                    if (CurrentPage < TotalPages) CurrentPage++;
                    break;
            }
            if (html is not null) PageHtmlChanged?.Invoke(html);
            await SaveChapterProgressAsync();
        }
    }
}
