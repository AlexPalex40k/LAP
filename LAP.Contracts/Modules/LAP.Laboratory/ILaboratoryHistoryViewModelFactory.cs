namespace LAP.Contracts.Modules.LAP.Laboratory;

public interface ILaboratoryHistoryViewModelFactory
{
    WindowBinding<ILaboratoryPartViewModel> Create();
}