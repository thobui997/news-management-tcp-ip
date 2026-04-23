using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NewsManagement.Client.Services;
using NewsManagement.Client.ViewModels;

namespace NewsManagement.Client.HostBuilders
{
    public static class AddViewModelsHostBuilderExtensions
    {
        public static IHostBuilder AddViewModels(this IHostBuilder hostBuilder)
        {
            hostBuilder.ConfigureServices(services =>
            {
                services.AddSingleton<ServerService>();

                services.AddTransient<CategoryViewModel>();
                services.AddSingleton<Func<CategoryViewModel>>((s) => () => s.GetRequiredService<CategoryViewModel>());
                services.AddSingleton<NavigationService<CategoryViewModel>>();

                services.AddTransient<NewsViewModel>();
                services.AddSingleton<Func<NewsViewModel>>((s) => () => s.GetRequiredService<NewsViewModel>());
                services.AddSingleton<NavigationService<NewsViewModel>>();

                services.AddTransient<ArchiveViewModel>();
                services.AddSingleton<Func<ArchiveViewModel>>((s) => () => s.GetRequiredService<ArchiveViewModel>());
                services.AddSingleton<NavigationService<ArchiveViewModel>>();

                services.AddSingleton<MainViewModel>();
            });

            return hostBuilder;
        }
    }
}