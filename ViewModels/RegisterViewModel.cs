using MovieManager.Helpers;
using MovieManager.Navigation;
using MovieManager.ViewModels.Base;
using System.Windows;
using System.Windows.Input;

namespace MovieManager.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly INavigationService _navigation;
        
        private string _username;
        private string _email;
        private string _password;
        private string _confirmPassword;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(ConfirmPassword));
            }
        }
        public ICommand RegisterCommand { get; }
        public ICommand GoLoginCommand { get; }

        public RegisterViewModel(INavigationService navigation)
        {
            _navigation = navigation;
            RegisterCommand = new RelayCommand(Register);
            GoLoginCommand = new RelayCommand(GoLogin);
        }

        private void GoLogin(object param)
        {
            _navigation.NavigateToLogin();
        }

        private void Register(object param)
        {
            // TODO:
            // 1. Validate input
            // 2. Save user to database
            // 3. Create user session

            // After successful registration:
            _navigation.NavigateToShell();
        }
    }
}