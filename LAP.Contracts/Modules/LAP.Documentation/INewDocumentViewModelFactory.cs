using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Documentation;

public interface INewDocumentViewModelFactory
{
    public UiBinding<IDocumentationPartViewModel> Create(ICommand backCommand);
}