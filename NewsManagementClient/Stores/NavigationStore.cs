using NewsManagement.Client.ViewModels;

namespace NewsManagement.Client.Stores
{
    public class NavigationStore
    {
        private IPageViewModel _currentViewModel;

        public IPageViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                if (_currentViewModel != null)
                {
                    _currentViewModel.IsActive = false;
                }

                _currentViewModel = value;

                if (_currentViewModel != null)
                {
                    _currentViewModel.IsActive = true;
                }

                OnCurrentViewModelChanged();
            }
        }

        public event Action CurrentViewModelChanged;

        private void OnCurrentViewModelChanged()
        {
            CurrentViewModelChanged?.Invoke();
        }
    }
}