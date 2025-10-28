using LAP.Contracts;
using System.Windows;
using LAP.ViewModels;
using LAP.Views;

namespace LAP
{
    public class MainWindowFactory : IMainWindowFactory
    {
        private readonly IMenuItemViewModelFactory _menuItemViewModelFactory;

        public MainWindowFactory(IMenuItemViewModelFactory menuItemViewModelFactory)
        {
            _menuItemViewModelFactory = menuItemViewModelFactory;
        }

        public Window CreateMainWindow()
        {
            var mainViewModel = new MainWindowViewModel(_menuItemViewModelFactory);
            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            return mainWindow;
        }
    }
}
