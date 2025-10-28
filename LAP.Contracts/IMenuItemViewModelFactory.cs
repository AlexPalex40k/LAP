using LAP.Contracts.Enums;
using LAP.Contracts.Interfaces;

namespace LAP.Contracts
{
    public interface IMenuItemViewModelFactory
    {
        public UiBinding<IModuleViewModel> Create(MenuItems menuItem);
    }
}
