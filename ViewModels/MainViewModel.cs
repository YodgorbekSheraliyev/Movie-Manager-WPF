using MovieManager.Navigation;
using MovieManager.ViewModels.Base;

namespace MovieManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        // Current Active Screen
        private ViewModelBase _currentView;

        public ViewModelBase CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        public MainViewModel(INavigationService navigationService)

        {
            _navigationService = navigationService;
            //NavigateToLogin();
            _navigationService.OnNavigate += viewmodel =>
            {
                CurrentView = viewmodel;
            };
            _navigationService.NavigateToShell();
        }
    }
}
