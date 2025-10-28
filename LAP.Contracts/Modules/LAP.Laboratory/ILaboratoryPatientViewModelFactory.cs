using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Laboratory;

public interface ILaboratoryPatientViewModelFactory
{
    UiBinding<ILaboratoryPartViewModel> Create(ICommand backCommand);
}