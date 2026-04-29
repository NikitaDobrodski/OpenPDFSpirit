using Microsoft.Web.WebView2.Core;
using OpenPDFSpirit.ViewModels.Pages;
using System.IO;
using System.Windows;
using Wpf.Ui.Abstractions.Controls;

namespace OpenPDFSpirit.Views.Pages
{
    public partial class ReaderPage : INavigableView<ReaderViewModel>
    {
        public ReaderViewModel ViewModel { get; }
        private bool _webViewInitialized = false;
        private string? _currentPdfPath;

        public ReaderPage(ReaderViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!_webViewInitialized)
            {
                var userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "OpenPDFSpirit", "WebView2"
                );

                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await PdfWebView.EnsureCoreWebView2Async(env);

                PdfWebView.CoreWebView2.Settings.IsStatusBarEnabled = false;
                PdfWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                PdfWebView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;

                PdfWebView.CoreWebView2.NewWindowRequested += (s, args) =>
                {
                    args.Handled = true;
                };

                PdfWebView.CoreWebView2.NavigationCompleted += (s, args) =>
                {
                    System.Diagnostics.Debug.WriteLine(
                        args.IsSuccess ? "Nav OK" : $"Nav failed: {args.WebErrorStatus}");
                };

                _webViewInitialized = true;
            }

            if (ViewModel.CurrentBook is not null)
                LoadPdf(ViewModel.CurrentBook.FilePath);
        }

        public void LoadPdf(string filePath)
        {
            _currentPdfPath = filePath;
            var fileUri = new Uri(filePath).AbsoluteUri;
            System.Diagnostics.Debug.WriteLine($"Loading: {fileUri}");
            PdfWebView.Source = new Uri(fileUri);
        }
    }
}