using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsManagement.Client.Models;

namespace NewsManagement.Client.ViewModels
{
    public partial class NewsViewModel : ObservableRecipient, IPageViewModel
    {
        [ObservableProperty]
        private ObservableCollection<News> _newsList = new()
        {
            new News { Id = 1, Title = "Quốc hội thông qua nghị quyết mới", Body = "Quốc hội đã biểu quyết thông qua nghị quyết về phát triển kinh tế - xã hội năm 2025 với tỷ lệ tán thành cao.", ImageLink = "https://example.com/images/news1.jpg", Category = new Category { Id = 1, Name = "Thời sự" } },
            new News { Id = 2, Title = "Thị trường chứng khoán tăng mạnh", Body = "VN-Index tăng hơn 15 điểm trong phiên giao dịch sáng nay, thanh khoản đạt mức cao nhất trong tháng.", ImageLink = "https://example.com/images/news2.jpg", Category = new Category { Id = 2, Name = "Kinh tế" } },
            new News { Id = 3, Title = "Đội tuyển Việt Nam vào chung kết", Body = "Sau trận bán kết kịch tính, đội tuyển bóng đá Việt Nam đã giành vé vào chung kết giải Đông Nam Á.", ImageLink = "https://example.com/images/news3.jpg", Category = new Category { Id = 3, Name = "Thể thao" } },
            new News { Id = 4, Title = "Apple ra mắt iPhone 17 Series", Body = "Apple chính thức công bố dòng iPhone 17 với nhiều cải tiến về camera AI và chip A19 mạnh mẽ hơn.", ImageLink = "https://example.com/images/news4.jpg", Category = new Category { Id = 4, Name = "Công nghệ" } },
            new News { Id = 5, Title = "Phim Việt đạt doanh thu kỷ lục", Body = "Bộ phim điện ảnh Việt Nam mới nhất đã vượt mốc 200 tỷ đồng doanh thu chỉ sau 2 tuần công chiếu.", ImageLink = "https://example.com/images/news5.jpg", Category = new Category { Id = 5, Name = "Giải trí" } },
        };

        [RelayCommand]
        private void DeleteNews(News news)
        {
            if (news is not null)
                NewsList.Remove(news);
        }
    }
}
