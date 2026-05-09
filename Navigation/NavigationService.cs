using Microsoft.Extensions.DependencyInjection;
using MovieManager.ViewModels;
using MovieManager.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieManager.Navigation
{
    public class NavigationService : INavigationService
    {
        private readonly MainViewModel _main;

        public NavigationService(MainViewModel main)
        {
            _main = main;
        }

        public void NavigateToLogin()
            => _main.NavigateToLogin();

        public void NavigateToRegister()
            => _main.NavigateToRegister();

        public void NavigateToShell()
            => _main.NavigateToShell();
        public void NavigateTo(ViewModelBase viewModel)
        {
            _main.CurrentView = viewModel;
        }
    }
}
