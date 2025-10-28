using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Reporting;
using LAP.Reporting.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace LAP.Reporting
{
    public class Module : IModuleStartup
    {
        public void AddImplementations(IServiceCollection serviceCollection)
        {
            serviceCollection.AddSingleton<IReportingViewModelFactory, ReportingViewModelFactory>();
        }
    }
}
