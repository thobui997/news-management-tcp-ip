using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsManagement.Client.Models;
using NewsManagement.Client.Services;

namespace NewsManagement.Client.ViewModels
{
    public partial class NewsViewModel : ObservableRecipient, IPageViewModel
    {
        private readonly ServerService _server;

        [ObservableProperty]
        private ObservableCollection<News> _newsList = [];

        public NewsViewModel(ServerService server)
        {
            _server = server;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var data = await _server.GetNewsAsync();
            NewsList = new ObservableCollection<News>(data);
        }

        [RelayCommand]
        private async Task DeleteNews(News news)
        {
            if (news is null) return;
            await _server.DeleteNewsAsync(news.Id);
            NewsList.Remove(news);
        }
    }
}
