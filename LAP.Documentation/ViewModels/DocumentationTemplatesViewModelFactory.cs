using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Documentation;
using LAP.Contracts;
using LAP.Documentation.Views;

namespace LAP.Documentation.ViewModels
{
    public class DocumentationTemplatesViewModelFactory : IDocumentationTemplatesViewModelFactory
    {
        public UiBinding<IDocumentationPartViewModel> Create(ICommand addNewDocumentCommand)
        {
            var viewModel = new DocumentationTemplatesViewModel(addNewDocumentCommand);
            var view = new DocumentationTemplatesView
            {
                DataContext = viewModel
            };

            return new UiBinding<IDocumentationPartViewModel>(view, viewModel);
        }
    }
}
