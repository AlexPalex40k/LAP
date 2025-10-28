using LAP.Contracts;
using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Warehouse;
using LAP.Warehouse.Views;

namespace LAP.Warehouse.ViewModels
{
    public class WarehouseViewModelFactory : IWarehouseViewModelFactory
    {
        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new WarehouseViewModel();
            var view = new WarehouseView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
