using System.Collections.ObjectModel;
using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Documentation;

namespace LAP.Documentation.ViewModels
{
    internal class DocumentationTemplatesViewModel : IDocumentationPartViewModel
    {
        public ICommand AddNewDocumentCommand { get; }

        public DocumentationTemplatesViewModel(ICommand addNewDocumentCommand)
        {
            AddNewDocumentCommand = addNewDocumentCommand;

            LoadDocuments();
        }

        public ObservableCollection<string> Documents { get; set; }

        private void LoadDocuments()
        {
            Documents = new ObservableCollection<string>()
            {
                "Документооборот 01.2025",
                "1С обследование 10.04.2025"
            };
        }
    }
}
