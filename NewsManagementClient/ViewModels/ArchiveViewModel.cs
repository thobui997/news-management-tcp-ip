using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using NewsManagement.Client.Models;
using NewsManagement.Client.Services;

namespace NewsManagement.Client.ViewModels
{
    public partial class ArchiveViewModel : ObservableRecipient, IPageViewModel
    {
        private readonly ServerService _server;

        [ObservableProperty]
        private ObservableCollection<Category> _archivedCategories = [];

        [ObservableProperty]
        private ObservableCollection<News> _archivedNews = [];

        public ArchiveViewModel(ServerService server)
        {
            _server = server;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var categories = await _server.GetArchivedCategoriesAsync();
            ArchivedCategories = new ObservableCollection<Category>(categories);

            var news = await _server.GetArchivedNewsAsync();
            ArchivedNews = new ObservableCollection<News>(news);
        }
    }
}
