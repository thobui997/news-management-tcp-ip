using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewsManagement.Client.Services;
using NewsManagement.Client.Stores;

namespace NewsManagement.Client.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly NavigationStore _navigationStore;
        private readonly NavigationService<CategoryViewModel> _categoryViewNavigationService;
        private readonly NavigationService<NewsViewModel> _newsViewNavigationService;
        private readonly NavigationService<ArchiveViewModel> _archiveViewNavigationService;

        public IPageViewModel CurrentViewModel => _navigationStore.CurrentViewModel;

        [ObservableProperty]
        private string _selectedMenu = "Category";

        public MainViewModel(
            NavigationStore navigationStore,
            NavigationService<CategoryViewModel> categoryViewNavigationService,
            NavigationService<NewsViewModel> newsViewNavigationService,
            NavigationService<ArchiveViewModel> archiveViewNavigationService
            )
        {
            _navigationStore = navigationStore;

            _categoryViewNavigationService = categoryViewNavigationService;
            _newsViewNavigationService = newsViewNavigationService;
            _archiveViewNavigationService = archiveViewNavigationService;

            _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;
        }

        private void OnCurrentViewModelChanged()
        {
            OnPropertyChanged(nameof(CurrentViewModel));
        }

        [RelayCommand]
        private void ShowCategory()
        {
            _categoryViewNavigationService.Navigate();
            SelectedMenu = "Category";
        }

        [RelayCommand]
        private void ShowNews()
        {
            _newsViewNavigationService.Navigate();
            SelectedMenu = "News";
        }

        [RelayCommand]
        private void ShowArchive()
        {
            _archiveViewNavigationService.Navigate();
            SelectedMenu = "Archive";
        }
    }
}