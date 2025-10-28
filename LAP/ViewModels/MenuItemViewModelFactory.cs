using LAP.Contracts;
using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Devices;
using LAP.Contracts.Modules.LAP.Documentation;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Contracts.Modules.LAP.Production;
using LAP.Contracts.Modules.LAP.Reporting;
using LAP.Contracts.Modules.LAP.Warehouse;
using LAP.Contracts.Modules.LAP.Workflow;
using LAP.Views;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.ViewModels
{
    public class MenuItemViewModelFactory : IMenuItemViewModelFactory
    {
        private readonly IProductionViewModelFactory? _productionViewModelFactory;
        private readonly ILaboratoryViewModelFactory? _laboratoryViewModelFactory;
        private readonly IDevicesViewModelFactory? _devicesViewModelFactory;
        private readonly IWorkflowViewModelFactory? _workflowViewModelFactory;
        private readonly IDocumentationViewModelFactory? _documentationViewModelFactory;
        private readonly IReportingViewModelFactory? _reportingViewModelFactory;
        private readonly IWarehouseViewModelFactory? _warehouseViewModelFactory;

        public MenuItemViewModelFactory(IServiceProvider serviceProvider)
        {
            _productionViewModelFactory = serviceProvider.GetService<IProductionViewModelFactory>();
            _laboratoryViewModelFactory = serviceProvider.GetService<ILaboratoryViewModelFactory>();
            _devicesViewModelFactory = serviceProvider.GetService<IDevicesViewModelFactory>();
            _workflowViewModelFactory = serviceProvider.GetService<IWorkflowViewModelFactory>();
            _documentationViewModelFactory = serviceProvider.GetService<IDocumentationViewModelFactory>();
            _reportingViewModelFactory = serviceProvider.GetService<IReportingViewModelFactory>();
            _warehouseViewModelFactory = serviceProvider.GetService<IWarehouseViewModelFactory>();
        }

        public UiBinding<IModuleViewModel> Create(MenuItems menuItem)
        {
            return menuItem switch
            {
                MenuItems.Production => _productionViewModelFactory?.Create(),
                MenuItems.Laboratory => _laboratoryViewModelFactory?.Create(),
                MenuItems.Devices => _devicesViewModelFactory?.Create(),
                MenuItems.Workflow => _workflowViewModelFactory?.Create(),
                MenuItems.Warehouse => _warehouseViewModelFactory?.Create(),
                MenuItems.Documentation => _documentationViewModelFactory?.Create(),
                MenuItems.Reporting => _reportingViewModelFactory?.Create(),
                MenuItems.Settings => CreateSettingsBinding(),
                _ => throw new ArgumentException($"{Resources.Dictionary.Unsupported_menu_item}: {menuItem}", nameof(menuItem))
            };
        }

        private static UiBinding<IModuleViewModel> CreateSettingsBinding()
        {
            var viewModel = new SettingsViewModel();
            var view = new SettingsView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}

