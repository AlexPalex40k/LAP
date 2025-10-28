using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Workflow;
using LAP.Workflow.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Workflow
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
            serviceCollection.AddSingleton<IWorkflowViewModelFactory, WorkflowViewModelFactory>();
        }
    }
}
