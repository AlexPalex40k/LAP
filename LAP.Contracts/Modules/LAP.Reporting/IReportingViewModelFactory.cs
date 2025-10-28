using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Reporting
{
    public interface IReportingViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
