using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Warehouse;
using LAP.Warehouse.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Warehouse
{
    public class Module : IModuleStartup
    {
        public void AddImplementations(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IWarehouseViewModelFactory, WarehouseViewModelFactory>();
        }
    }
}
