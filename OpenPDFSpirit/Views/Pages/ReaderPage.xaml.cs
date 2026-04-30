using Microsoft.Extensions.DependencyInjection;
using Microsoft.Web.WebView2.Core;
using OpenPDFSpirit.Models;
using OpenPDFSpirit.Services;
using OpenPDFSpirit.ViewModels.Pages;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using Wpf.Ui.Abstractions.Controls;
using WpfKey = System.Windows.Input.Key;
using WpfKeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace OpenPDFSpirit.Views.Pages
{
    public partial class ReaderPage : INavigableView<ReaderViewModel>
    {
        public ReaderViewModel ViewModel { get; }
        private bool _webViewInitialized = false;

        private const string SelectionScript = """
            (function() {
                if (window._selectionListenerAdded) return;
                window._selectionListenerAdded = true;
                document.addEventListener('mouseup', function() {
                    var sel = window.getSelection().toString().trim();
                    if (sel.length > 0) {
                        window.chrome.webview.postMessage(JSON.stringify({ type: 'selection', text: sel }));
                    }
                });
            })();
            """;

        public ReaderPage(ReaderViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;
            InitializeComponent();
            Loaded += OnLoaded;
            KeyDown += OnKeyDown;
        }

        private void OnKeyDown(object sender, WpfKeyEventArgs e)
        {
            if (!ViewModel.HasChapters) return;

            if (e.Key == WpfKey.Right || e.Key == WpfKey.Down)
            {
                ViewModel.NextPageCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == WpfKey.Left || e.Key == WpfKey.Up)
            {
                ViewModel.PrevPageCommand.Execute(null);
                e.Handled = true;
            }
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!_webViewInitialized)
            {
                var userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "OpenPDFSpirit", "WebView2");

                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await PdfWebView.EnsureCoreWebView2Async(env);

                PdfWebView.CoreWebView2.Settings.IsStatusBarEnabled = false;
                PdfWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                PdfWebView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;

                PdfWebView.CoreWebView2.NewWindowRequested += (s, args) => args.Handled = true;

                PdfWebView.CoreWebView2.DocumentTitleChanged += async (s, args) =>
                {
                    var title = PdfWebView.CoreWebView2.DocumentTitle;
                    var match = Regex.Match(title, @"\((\d+) of (\d+)\)");
                    if (match.Success)
                    {
                        var current = int.Parse(match.Groups[1].Value);
                        var total = int.Parse(match.Groups[2].Value);
                        await SaveProgressAsync(current, total);
                    }
                };

                PdfWebView.CoreWebView2.NavigationCompleted += async (s, args) =>
                {
                    if (args.IsSuccess && ViewModel.Mode != ReaderMode.Pdf)
                        await PdfWebView.CoreWebView2.ExecuteScriptAsync(SelectionScript);
                };

                PdfWebView.CoreWebView2.WebMessageReceived += (s, args) =>
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(args.WebMessageAsJson);
                        var root = doc.RootElement;
                        if (root.TryGetProperty("type", out var typeProp) &&
                            typeProp.GetString() == "selection" &&
                            root.TryGetProperty("text", out var textProp))
                        {
                            var text = textProp.GetString() ?? string.Empty;
                            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                            {
                                ViewModel.SelectedText = text;
                                ViewModel.IsBookmarksPanelOpen = true;
                                ViewModel.CurrentTab = SidebarTab.Annotations;
                            });
                        }
                    }
                    catch { }
                };

                ViewModel.PageHtmlChanged += html =>
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (html is not null)
                            PdfWebView.NavigateToString(html);
                    });
                };

                ViewModel.PdfPageNavigationRequested += page =>
                {
                    if (ViewModel.CurrentBook is null) return;
                    var fileUri = new Uri(ViewModel.CurrentBook.FilePath).AbsoluteUri;
                    PdfWebView.Source = new Uri($"{fileUri}#page={page}");
                };

                _webViewInitialized = true;
            }

            if (ViewModel.CurrentBook is not null)
                OpenBook(ViewModel.CurrentBook);
        }

        private void OpenBook(Book book)
        {
            var html = ViewModel.GetCurrentHtml();
            if (html is not null)
            {
                PdfWebView.NavigateToString(html);
            }
            else
            {
                var fileUri = new Uri(book.FilePath).AbsoluteUri;
                PdfWebView.Source = new Uri(fileUri);
            }
        }

        private async Task SaveProgressAsync(int currentPage, int totalPages)
        {
            if (ViewModel.CurrentBook is null) return;

            ViewModel.CurrentPage = currentPage;
            ViewModel.TotalPages = totalPages;

            var db = App.Services.GetRequiredService<DatabaseService>();
            await db.SaveProgressAsync(new ReadingProgress
            {
                BookId = ViewModel.CurrentBook.Id,
                CurrentPage = currentPage,
                TotalPages = totalPages,
                LastReadAt = DateTime.Now
            });
        }
    }
}
