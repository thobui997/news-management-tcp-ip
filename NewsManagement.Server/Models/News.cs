namespace NewsManagement.Server.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string ImageLink { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public Category Category { get; set; } = new();
    }
}