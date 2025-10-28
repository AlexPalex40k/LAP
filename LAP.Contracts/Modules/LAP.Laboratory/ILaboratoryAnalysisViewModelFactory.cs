using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Laboratory;

public interface ILaboratoryAnalysisViewModelFactory
{
    UiBinding<ILaboratoryPartViewModel> Create(ICommand backCommand);
}