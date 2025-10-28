using LAP.Contracts.Interfaces;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Documentation;
using LAP.Documentation.Views;

namespace LAP.Documentation.ViewModels
{
    public class DocumentationViewModelFactory : IDocumentationViewModelFactory
    {
        private readonly INewDocumentViewModelFactory _newDocumentViewModelFactory;
        private readonly IDocumentationTemplatesViewModelFactory _documentationTemplatesViewModelFactory;

        public DocumentationViewModelFactory(
            INewDocumentViewModelFactory newDocumentViewModelFactory,
            IDocumentationTemplatesViewModelFactory documentationTemplatesViewModelFactory)
        {
            _newDocumentViewModelFactory = newDocumentViewModelFactory;
            _documentationTemplatesViewModelFactory = documentationTemplatesViewModelFactory;
        }

        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new DocumentationViewModel(_newDocumentViewModelFactory, _documentationTemplatesViewModelFactory);
            var view = new DocumentationView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
