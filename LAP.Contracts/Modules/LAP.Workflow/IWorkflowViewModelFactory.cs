using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Workflow
{
    public interface IWorkflowViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
