using MovieManager.Navigation;
using MovieManager.ViewModels.Base;

namespace MovieManager.ViewModels
{
    public class MainViewModel: ViewModelBase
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

        public MainViewModel()

        {
            _navigationService = new NavigationService(this);
            //NavigateToLogin();
            NavigateToShell();
        }

        public void NavigateToLogin()
        {
            CurrentView = new LoginViewModel(_navigationService);
        }

        public void NavigateToRegister()
        {
            CurrentView = new RegisterViewModel(_navigationService);
        }

        public void NavigateToShell()
        {
            CurrentView = new ShellViewModel(_navigationService);
        }
    }
}
