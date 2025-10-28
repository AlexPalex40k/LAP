using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Production;

public interface IProductionProcessCardViewModelFactory
{
    public UiBinding<IProductionProcessCardViewModel> Create(ICommand backCommand, ICommand startProcessCommand);
}