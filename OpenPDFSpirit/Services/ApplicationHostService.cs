using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenPDFSpirit.Views.Pages;
using OpenPDFSpirit.Views.Windows;
using Wpf.Ui;
using WpfApplication = System.Windows.Application;

namespace OpenPDFSpirit.Services
{
    /// <summary>
    /// Представляет службу хоста приложения, которая управляет жизненным циклом приложения WPF.
    /// </summary>
    public class ApplicationHostService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider; // Сервис-провайдер для разрешения зависимостей
        private INavigationWindow _navigationWindow; // Навигационное окно приложения

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ApplicationHostService"/>.
        /// </summary>
        public ApplicationHostService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Стартует службу хоста приложения и обрабатывает активацию приложения.
        /// </summary>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await HandleActivationAsync();
        }

        /// <summary>
        /// Останавливает службу хоста приложения.
        /// </summary>
        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// Обрабатывает активацию приложения.
        /// </summary>
        private async Task HandleActivationAsync()
        {
            if (!WpfApplication.Current.Windows.OfType<MainWindow>().Any())
            {
                _navigationWindow = (
                    _serviceProvider.GetService(typeof(INavigationWindow)) as INavigationWindow
                )!;
                _navigationWindow!.ShowWindow();
                _navigationWindow.Navigate(typeof(Views.Pages.DashboardPage));
            }

            await Task.CompletedTask;
        }
    }
}