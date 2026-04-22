using System.ComponentModel;

namespace NewsManagement.Client.ViewModels
{
    public interface IPageViewModel : INotifyPropertyChanged
    {
        bool IsActive { get; set; }
    }
}