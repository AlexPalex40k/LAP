using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Production
{
    public interface IProductionViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
