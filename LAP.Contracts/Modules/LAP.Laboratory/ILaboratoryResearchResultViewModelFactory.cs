namespace LAP.Contracts.Modules.LAP.Laboratory;

public interface ILaboratoryResearchResultViewModelFactory
{
    public WindowBinding<ILaboratoryPartViewModel> Create();
}