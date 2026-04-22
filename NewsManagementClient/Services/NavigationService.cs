using NewsManagement.Client.Stores;
using NewsManagement.Client.ViewModels;

namespace NewsManagement.Client.Services
{
    public class NavigationService<TViewModel> where TViewModel : IPageViewModel
    {
        private readonly NavigationStore _navigationStore;
        private readonly Func<TViewModel> _createViewModel;

        public NavigationService(NavigationStore navigationStore, Func<TViewModel> createViewModel)
        {
            _navigationStore = navigationStore;
            _createViewModel = createViewModel;
        }

        public void Navigate()
        {
            _navigationStore.CurrentViewModel = _createViewModel();
        }
    }
}