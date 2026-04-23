using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using NewsManagement.Client.Models;

namespace NewsManagement.Client.ViewModels
{
    public partial class ArchiveViewModel : ObservableRecipient, IPageViewModel
    {
        [ObservableProperty]
        private ObservableCollection<Category> _archivedCategories = new()
        {
            new Category { Id = 6, Name = "Khoa học", Description = "Tin tức khoa học, nghiên cứu và khám phá", CreatedAt = new DateTime(2023, 8, 12) },
            new Category { Id = 7, Name = "Sức khỏe", Description = "Tin tức y tế, sức khỏe cộng đồng", CreatedAt = new DateTime(2023, 9, 3) },
            new Category { Id = 8, Name = "Du lịch", Description = "Tin tức du lịch trong và ngoài nước", CreatedAt = new DateTime(2023, 11, 20) },
        };

        [ObservableProperty]
        private ObservableCollection<News> _archivedNews = new()
        {
            new News { Id = 6, Title = "Phát hiện hành tinh mới", Body = "Các nhà khoa học NASA vừa công bố phát hiện một hành tinh có thể tồn tại sự sống ngoài hệ mặt trời.", ImageLink = "https://example.com/images/archive1.jpg", Category = new Category { Id = 1, Name = "Khoa học" } },
            new News { Id = 7, Title = "Dịch bệnh mới được kiểm soát", Body = "Bộ Y tế thông báo dịch bệnh tại các tỉnh miền Nam đã được kiểm soát hoàn toàn sau 3 tuần triển khai biện pháp phòng chống.", ImageLink = "https://example.com/images/archive2.jpg", Category = new Category { Id = 2, Name = "Sức khỏe" } },
            new News { Id = 8, Title = "Top 10 điểm du lịch 2024", Body = "Tạp chí Travel & Leisure công bố danh sách 10 điểm du lịch hàng đầu châu Á năm 2024, trong đó có 2 điểm tại Việt Nam.", ImageLink = "https://example.com/images/archive3.jpg", Category = new Category { Id = 3, Name = "Du lịch" } },
        };
    }
}
