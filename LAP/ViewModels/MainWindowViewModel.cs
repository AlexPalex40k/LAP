using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using LAP.Contracts;
using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Production;

namespace LAP.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private const string DefaultMainTitle = "MainTitle";
        private const string DefaultMenuText = "MainMenuMainTextBlock";

        private readonly IMenuItemViewModelFactory _menuItemViewModelFactory;
        private UiBinding<IModuleViewModel> _selectedMenuItemVm = null!;

        public MainWindowViewModel(IMenuItemViewModelFactory menuItemViewModelFactory)
        {
            _menuItemViewModelFactory = menuItemViewModelFactory;

            MainTitle = DefaultMainTitle;
            MainMenuMainTextBlock = DefaultMenuText;

            PopulateMenuItems();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<UiBinding<IModuleViewModel>> MenuItemUiBindings { get; } = new();

        public string MainTitle { get; set; }

        public string MainMenuMainTextBlock { get; set; } = DefaultMenuText;

        public UiBinding<IModuleViewModel> SelectedMenuItemVm
        {
            get => _selectedMenuItemVm;
            set
            {
                if (_selectedMenuItemVm != value)
                {
                    _selectedMenuItemVm = value;
                    OnPropertyChanged();
                }
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void PopulateMenuItems()
        {
            var modules = AppConfig.GetEnabledModules();
            if (modules == null)
            {
                throw new InvalidOperationException(Resources.Dictionary.Configuration_with_enabled_modules_is_not_found);
            }

            var enabledModules = modules.ToList();

            foreach (var moduleName in enabledModules)
            {
                if (!Enum.TryParse(typeof(MenuItems), moduleName, out var parsedEnum) || parsedEnum is not MenuItems menuItem)
                {
                    continue;
                }

                var binding = _menuItemViewModelFactory.Create(menuItem);
                MenuItemUiBindings.Add(binding);
            }

            if (enabledModules.FirstOrDefault(_ => Equals("Settings")) == null)
            {
                var settingsBinding = _menuItemViewModelFactory.Create(MenuItems.Settings);
                MenuItemUiBindings.Add(settingsBinding);
            }

            if (MenuItemUiBindings.Count == 0)
            {
                return;
            }

            var priorityModule = MenuItemUiBindings.FirstOrDefault(binding => binding?.Vm is IProductionViewModel);
            SelectedMenuItemVm = priorityModule ?? MenuItemUiBindings[0];
        }
    }
}
