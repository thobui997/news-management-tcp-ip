using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsManagement.Client.Models;
using NewsManagement.Client.Services;
using System.Collections.ObjectModel;

namespace NewsManagement.Client.ViewModels
{
    public partial class CategoryViewModel : ObservableRecipient, IPageViewModel
    {
        private readonly ServerService _server;

        [ObservableProperty]
        private ObservableCollection<Category> _categories = [];

        public CategoryViewModel(ServerService server)
        {
            _server = server;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var data = await _server.GetCategoriesAsync();
            Categories = new ObservableCollection<Category>(data);
        }

        [RelayCommand]
        private async Task DeleteCategory(Category category)
        {
            if (category is null) return;
            await _server.DeleteCategoryAsync(category.Id);
            Categories.Remove(category);
        }
    }
}
