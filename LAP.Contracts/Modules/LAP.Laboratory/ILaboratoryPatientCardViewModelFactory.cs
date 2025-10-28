using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Laboratory;

public interface ILaboratoryPatientCardViewModelFactory
{
    public UiBinding<ILaboratoryPartViewModel> Create(ICommand backCommand, ICommand showPatientHistoryCommand);
}