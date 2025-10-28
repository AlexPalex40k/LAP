using System.Windows.Input;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Documentation;
using LAP.Documentation.Views;

namespace LAP.Documentation.ViewModels
{
    public class NewDocumentViewModelFactory : INewDocumentViewModelFactory
    {
        public UiBinding<IDocumentationPartViewModel> Create(ICommand backCommand)
        {
            var viewModel = new NewDocumentViewModel(backCommand);
            var view = new NewDocumentView
            {
                DataContext = viewModel
            };

            return new UiBinding<IDocumentationPartViewModel>(view, viewModel);
        }
    }
}
