using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Laboratory;

public interface ILaboratoryResearchViewModelFactory
{
    UiBinding<ILaboratoryPartViewModel> Create(ICommand addNewAnalysisCommand, ICommand addNewPatientCommand,
        ICommand showPatientCardCommand, ICommand showResearchResultCommand);
}