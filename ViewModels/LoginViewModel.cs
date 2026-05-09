using MovieManager.Helpers;
using MovieManager.Navigation;
using MovieManager.ViewModels.Base;
using System.Windows.Input;

namespace MovieManager.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly INavigationService _navigation;

        // -----------------------------
        // Properties
        // -----------------------------
        private string _email = "test@mail.com";
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        private string _password = "test";
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        public ICommand LoginCommand { get; }
        public ICommand GoRegisterCommand { get; }
        public LoginViewModel(INavigationService navigation)
        {
            _navigation = navigation;
            LoginCommand = new RelayCommand(Login);
            GoRegisterCommand = new RelayCommand(OpenRegister);
        }
        private void Login(object param)
        {
            _navigation.NavigateToShell();
        }
        private void OpenRegister(object param)
        {
            _navigation.NavigateToRegister();
        }
    }
}
