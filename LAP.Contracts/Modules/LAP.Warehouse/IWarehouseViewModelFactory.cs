using LAP.Contracts.Interfaces;

namespace LAP.Contracts.Modules.LAP.Warehouse
{
    public interface IWarehouseViewModelFactory
    {
        UiBinding<IModuleViewModel> Create();
    }
}
