using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Laboratory
{
    public interface ILaboratoryViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
