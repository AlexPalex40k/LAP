using System.Windows.Input;

namespace LAP.Contracts.Modules.LAP.Documentation;

public interface IDocumentationTemplatesViewModelFactory
{
    public UiBinding<IDocumentationPartViewModel> Create(ICommand addNewDocumentCommand);
}