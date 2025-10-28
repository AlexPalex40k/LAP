using LAP.Contracts.Interfaces;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Production;
using LAP.Production.Views;

namespace LAP.Production.ViewModels
{
    public class ProductionViewModelFactory: IProductionViewModelFactory
    {
        private readonly IProductionProcessViewModelFactory _productionProcessViewModelFactory;
        private readonly IProductionProcessCardViewModelFactory _productionProcessCardViewModelFactory;

        public ProductionViewModelFactory(
            IProductionProcessCardViewModelFactory productionProcessCardViewModelFactory, 
            IProductionProcessViewModelFactory productionProcessViewModelFactory)
        {
            _productionProcessViewModelFactory = productionProcessViewModelFactory;
            _productionProcessCardViewModelFactory = productionProcessCardViewModelFactory;
        }

        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new ProductionViewModel(_productionProcessViewModelFactory, _productionProcessCardViewModelFactory);
            var view = new ProductionView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
