using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Production;
using LAP.Production.Views;
using System.Windows.Input;

namespace LAP.Production.ViewModels
{
    public class ProductionProcessCardViewModelFactory : IProductionProcessCardViewModelFactory
    {
        public UiBinding<IProductionProcessCardViewModel> Create(ICommand backCommand, ICommand startProcessCommand)
        {
            var viewModel = new ProductionProcessCardViewModel(backCommand, startProcessCommand);
            var view = new ProductionProcessCardView
            {
                DataContext = viewModel
            };

            return new UiBinding<IProductionProcessCardViewModel>(view, viewModel);
        }
    }
}
