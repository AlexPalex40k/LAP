using LAP.Contracts;
using LAP.Contracts.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using LAP.ViewModels;

namespace LAP
{
    /// <summary>
    /// Extension for '<see cref="IServiceCollection"/>' (Microsoft.Extensions.DependencyInjection)
    /// </summary>
    public class Module : IModuleStartup
    {
        /// <summary>
        /// Add Ui implementation to DI.
        /// </summary>
        /// <param name="serviceCollection">Services.</param>
        /// <returns></returns>
        public void AddImplementations(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IMainWindowFactory, MainWindowFactory>();
            serviceCollection.AddSingleton<IMenuItemViewModelFactory, MenuItemViewModelFactory>();
        }
    }
}
