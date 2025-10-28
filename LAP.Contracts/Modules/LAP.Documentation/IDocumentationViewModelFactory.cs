using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Documentation
{
    public interface IDocumentationViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
