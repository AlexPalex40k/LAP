using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Laboratory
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
            serviceCollection.AddSingleton<ILaboratoryViewModelFactory, LaboratoryViewModelFactory>();
            serviceCollection.AddSingleton<ILaboratoryHistoryViewModelFactory, LaboratoryHistoryViewModelFactory>();
            serviceCollection.AddSingleton<ILaboratoryPatientViewModelFactory, LaboratoryPatientViewModelFactory>();
            serviceCollection.AddSingleton<ILaboratoryPatientCardViewModelFactory, LaboratoryPatientCardViewModelFactory>();
            serviceCollection.AddSingleton<ILaboratoryResearchViewModelFactory, LaboratoryResearchViewModelFactory>();
            serviceCollection.AddSingleton<ILaboratoryAnalysisViewModelFactory, LaboratoryAnalysisViewModelFactory>();
            serviceCollection.AddSingleton<ILaboratoryResearchResultViewModelFactory, LaboratoryResearchResultViewModelFactory>();
        }
    }
}
