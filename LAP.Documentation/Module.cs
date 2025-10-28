using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Documentation;
using LAP.Documentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Documentation
{
    public class Module : IModuleStartup
    {
        /// <summary>
        /// Add Ui implementation to DI.
        /// </summary>
        /// <param name="serviceCollection">Services.</param>
        /// <returns></returns>
        public void AddImplementations( IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IDocumentationViewModelFactory, DocumentationViewModelFactory>();
            serviceCollection.AddSingleton<IDocumentationTemplatesViewModelFactory, DocumentationTemplatesViewModelFactory>();
            serviceCollection.AddSingleton<INewDocumentViewModelFactory, NewDocumentViewModelFactory>();
        }
    }
}
