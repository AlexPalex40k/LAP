using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Production;
using LAP.Production.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Production
{
    public class Module : IModuleStartup
    {
        /// <summary>
        /// Add Ui implementation to DI.
        /// </summary>
        /// <param name="serviceCollection">Services.</param>
        /// <returns></returns>
        public void AddImplementations(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IProductionViewModelFactory, ProductionViewModelFactory>();
            serviceCollection.AddSingleton<IProductionProcessViewModelFactory, ProductionProcessViewModelFactory>();
            serviceCollection.AddSingleton<IProductionProcessCardViewModelFactory, ProductionProcessCardViewModelFactory>();
        }
    }
}
