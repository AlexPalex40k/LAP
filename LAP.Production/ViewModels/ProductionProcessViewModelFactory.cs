using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Production;
using LAP.Contracts;
using LAP.Production.Views;

namespace LAP.Production.ViewModels
{
    public class ProductionProcessViewModelFactory : IProductionProcessViewModelFactory
    {
        public UiBinding<IProductionProcessViewModel> Create(ICommand addNewProcessCommand)
        {
            var viewModel = new ProductionProcessViewModel(addNewProcessCommand);
            var view = new ProductionProcessView
            {
                DataContext = viewModel
            };

            return new UiBinding<IProductionProcessViewModel>(view, viewModel);
        }
    }
}
