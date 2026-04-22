using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NewsManagement.Client.HostBuilders;
using NewsManagement.Client.Services;
using NewsManagement.Client.Stores;
using NewsManagement.Client.ViewModels;
using System.Windows;

namespace NewsManagement.Client
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host
                .CreateDefaultBuilder()
                .AddViewModels()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton<NavigationStore>();
                    services.AddSingleton(s => new MainWindow()
                    {
                        DataContext = s.GetRequiredService<MainViewModel>()
                    });
                })
                .Build();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            _host.Start();

            NavigationService<CategoryViewModel> navigationService = _host.Services.GetRequiredService<NavigationService<CategoryViewModel>>();
            navigationService.Navigate();

            MainWindow = _host.Services.GetRequiredService<MainWindow>();
            MainWindow.Show();

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host.Dispose();
            base.OnExit(e);
        }
    }
}