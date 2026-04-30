using OpenPDFSpirit.Services;
using Wpf.Ui.Abstractions.Controls;
using Wpf.Ui.Appearance;

namespace OpenPDFSpirit.ViewModels.Pages
{
    public partial class SettingsViewModel : ObservableObject, INavigationAware
    {
        private readonly SettingsService _settings;
        private bool _isInitialized = false;

        [ObservableProperty]
        private string _appVersion = string.Empty;

        [ObservableProperty]
        private ApplicationTheme _currentTheme = ApplicationTheme.Unknown;

        [ObservableProperty]
        private int _epubFontSize = 18;

        [ObservableProperty]
        private string _epubFontFamily = "Georgia";

        public static IReadOnlyList<string> FontFamilies { get; } =
            ["Georgia", "Times New Roman", "Arial", "Segoe UI", "Courier New"];

        public SettingsViewModel(SettingsService settings)
        {
            _settings = settings;
        }

        public Task OnNavigatedToAsync()
        {
            if (!_isInitialized)
                InitializeViewModel();
            return Task.CompletedTask;
        }

        public Task OnNavigatedFromAsync() => Task.CompletedTask;

        private void InitializeViewModel()
        {
            CurrentTheme = ApplicationThemeManager.GetAppTheme();
            AppVersion = System.Reflection.Assembly.GetExecutingAssembly()
                .GetName().Version?.ToString(3) ?? "1.0.0";

            EpubFontSize = _settings.EpubFontSize;
            EpubFontFamily = _settings.EpubFontFamily;

            _isInitialized = true;
        }

        partial void OnEpubFontSizeChanged(int value)
        {
            _settings.EpubFontSize = value;
            _settings.Save();
        }

        partial void OnEpubFontFamilyChanged(string value)
        {
            _settings.EpubFontFamily = value;
            _settings.Save();
        }

        [RelayCommand]
        private void ChangeTheme(string parameter)
        {
            var theme = parameter == "theme_light" ? ApplicationTheme.Light : ApplicationTheme.Dark;
            if (CurrentTheme == theme) return;

            ApplicationThemeManager.Apply(theme);
            CurrentTheme = theme;
            _settings.Theme = theme == ApplicationTheme.Light ? "Light" : "Dark";
            _settings.Save();
        }
    }
}
