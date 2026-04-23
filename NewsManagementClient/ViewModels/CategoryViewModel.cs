using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsManagement.Client.Models;
using System.Collections.ObjectModel;

namespace NewsManagement.Client.ViewModels
{
    public partial class CategoryViewModel : ObservableRecipient, IPageViewModel
    {
        [ObservableProperty]
        private ObservableCollection<Category> _categories = new()
        {
            new Category { Id = 1, Name = "Thời sự", Description = "Tin tức thời sự trong nước và quốc tế", CreatedAt = new DateTime(2024, 1, 10) },
            new Category { Id = 2, Name = "Kinh tế", Description = "Tin tức kinh tế, tài chính, thị trường", CreatedAt = new DateTime(2024, 2, 5) },
            new Category { Id = 3, Name = "Thể thao", Description = "Tin tức thể thao trong và ngoài nước", CreatedAt = new DateTime(2024, 3, 1) },
            new Category { Id = 4, Name = "Công nghệ", Description = "Tin tức công nghệ, khoa học kỹ thuật", CreatedAt = new DateTime(2024, 4, 15) },
            new Category { Id = 5, Name = "Giải trí", Description = "Tin tức giải trí, âm nhạc, điện ảnh", CreatedAt = new DateTime(2024, 5, 20) },
        };

        [RelayCommand]
        private void DeleteCategory(Category category)
        {
            if (category is not null)
                Categories.Remove(category);
        }
    }
}