using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Documentation;

namespace LAP.Documentation.ViewModels
{
    internal class NewDocumentViewModel : IDocumentationPartViewModel
    {
        public NewDocumentViewModel(ICommand backCommand)
        {
            BackCommand = backCommand;
        }

        public ICommand BackCommand { get; }
    }
}
