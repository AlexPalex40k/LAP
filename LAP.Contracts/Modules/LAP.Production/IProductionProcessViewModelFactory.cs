using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Production;

public interface IProductionProcessViewModelFactory
{
    UiBinding<IProductionProcessViewModel> Create(ICommand addNewProcessCommand);
}