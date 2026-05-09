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
        private readonly IServiceProvider _serviceProvider;
        public event Action<ViewModelBase> OnNavigate;
        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void NavigateToLogin()
        {
            var vm = _serviceProvider.GetRequiredService<LoginViewModel>();
            OnNavigate?.Invoke(vm);
        }

        public void NavigateToRegister()
        {
            var vm = _serviceProvider.GetRequiredService<RegisterViewModel>();
            OnNavigate?.Invoke(vm);
        }

        public void NavigateToShell()
        {
            var vm = _serviceProvider.GetRequiredService<ShellViewModel>();
            OnNavigate?.Invoke(vm);
        }
    }
}
