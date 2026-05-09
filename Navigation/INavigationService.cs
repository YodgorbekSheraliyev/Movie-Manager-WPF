using MovieManager.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieManager.Navigation
{
    public interface INavigationService
    {
        event Action<ViewModelBase> OnNavigate;
        void NavigateToLogin();
        void NavigateToRegister();
        void NavigateToShell();
    }
}
