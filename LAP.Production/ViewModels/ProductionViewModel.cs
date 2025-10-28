using LAP.Contracts;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Production;
using System.Windows;
using System.Windows.Input;
using LAP.Resources;

namespace LAP.Production.ViewModels
{
    public class ProductionViewModel : BaseViewModel, IProductionViewModel
    {
        public ProductionViewModel(
            IProductionProcessViewModelFactory productionProcessViewModelFactory,
            IProductionProcessCardViewModelFactory productionProcessCardViewModelFactory)
        {
            DictionaryModuleHeader = "ProductionTab";
            ModuleIcon = "🚀";

            AddNewProcessCommand = new RelayCommand(_ => AddNewProcess());
            BackCommand = new RelayCommand(_ => BackToProcessView());
            StartProcessCommand = new RelayCommand(_ => StartProcess());
            IsProcessVisible = true;

            ProductionProcessUiBinding = productionProcessViewModelFactory.Create(AddNewProcessCommand);
            ProductionProcessCardUiBinding = productionProcessCardViewModelFactory.Create(BackCommand, StartProcessCommand);
        }

        public ICommand AddNewProcessCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand StartProcessCommand { get; }

        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }
        public UiBinding<IProductionProcessViewModel> ProductionProcessUiBinding { get; set; }
        public UiBinding<IProductionProcessCardViewModel> ProductionProcessCardUiBinding { get; set; }

        private bool _isProcessVisible;
        public bool IsProcessVisible
        {
            get => _isProcessVisible;
            set => SetProperty(ref _isProcessVisible, value);
        }

        private void AddNewProcess()
        {
            IsProcessVisible = false;
        }
        private void StartProcess()
        {
            MessageBox.Show(
                messageBoxText: $"{Dictionary.ProcessIsStarted} {Dictionary.StubMessage}",
                caption: Dictionary.Stub,
                button: MessageBoxButton.OK,
                icon: MessageBoxImage.Information,
                defaultResult: MessageBoxResult.OK);

            var window = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this);

            if (window != null)
            {
                window.Close();
            }

            IsProcessVisible = true;
        }

        private void BackToProcessView()
        {
            IsProcessVisible = true;
        }
    }
}
