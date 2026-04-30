using OpenPDFSpirit.Models;
using OpenPDFSpirit.ViewModels.Pages;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Wpf.Ui.Abstractions.Controls;

namespace OpenPDFSpirit.Views.Pages
{
    public partial class DashboardPage : INavigableView<DashboardViewModel>
    {
        public DashboardViewModel ViewModel { get; }

        public DashboardPage(DashboardViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private CollectionViewSource? _booksSource;

        private void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
        {
            _booksSource = new CollectionViewSource();
            BindingOperations.SetBinding(_booksSource, CollectionViewSource.SourceProperty,
                new System.Windows.Data.Binding(nameof(ViewModel.Books)) { Source = ViewModel });

            _booksSource.GroupDescriptions.Add(new PropertyGroupDescription(nameof(Book.FolderName)));
            _booksSource.Filter += OnBooksFilter;
            ApplySorting();

            ViewModel.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(ViewModel.SearchText))
                    _booksSource.View.Refresh();
                else if (args.PropertyName == nameof(ViewModel.CurrentSort))
                    ApplySorting();
            };

            BooksItemsControl.ItemsSource = _booksSource.View;
        }

        private void ApplySorting()
        {
            if (_booksSource is null) return;
            _booksSource.SortDescriptions.Clear();
            _booksSource.SortDescriptions.Add(new SortDescription(nameof(Book.FolderName), ListSortDirection.Ascending));

            var (prop, dir) = ViewModel.CurrentSort switch
            {
                SortMode.Author    => (nameof(Book.Author),       ListSortDirection.Ascending),
                SortMode.AddedAt   => (nameof(Book.AddedAt),      ListSortDirection.Descending),
                SortMode.LastOpenedAt => (nameof(Book.LastOpenedAt), ListSortDirection.Descending),
                _                  => (nameof(Book.Title),        ListSortDirection.Ascending)
            };
            _booksSource.SortDescriptions.Add(new SortDescription(prop, dir));
        }

        private void OnBooksFilter(object sender, FilterEventArgs e)
        {
            if (e.Item is not Book book) { e.Accepted = false; return; }

            var search = ViewModel.SearchText;
            if (string.IsNullOrWhiteSpace(search)) { e.Accepted = true; return; }

            e.Accepted = book.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                      || book.Author.Contains(search, StringComparison.OrdinalIgnoreCase);
        }

        private void Card_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not FrameworkElement card || card.Tag is not Book book)
                return;

            var menu = new ContextMenu();
            var item = new MenuItem { Header = "Удалить из библиотеки" };
            item.Click += async (s, args) => await ViewModel.DeleteBookAsync(book);
            menu.Items.Add(item);
            menu.IsOpen = true;
            e.Handled = true;
        }
    }
}
