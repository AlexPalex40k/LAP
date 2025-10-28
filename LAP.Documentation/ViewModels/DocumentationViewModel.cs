using System.Windows.Input;
using LAP.Contracts;
using LAP.Contracts.Helpers;
using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Documentation;

namespace LAP.Documentation.ViewModels
{
    public class DocumentationViewModel : BaseViewModel, IModuleViewModel
    {
        public DocumentationViewModel(
            INewDocumentViewModelFactory newDocumentViewModelFactory,
            IDocumentationTemplatesViewModelFactory documentationTemplatesViewModelFactory)
        {
            DictionaryModuleHeader = "DocumentationTab";
            ModuleIcon = "📝";

            AddNewDocumentCommand = new RelayCommand(_ => AddNewDocument());
            BackCommand = new RelayCommand(_ => Back());

            NewDocumentUiBinding = newDocumentViewModelFactory.Create(BackCommand);
            DocumentationTemplatesUiBinding = documentationTemplatesViewModelFactory.Create(AddNewDocumentCommand);

            CurrentUiBinding = DocumentationTemplatesUiBinding;
        }
        private void Back()
        {
            CurrentUiBinding = DocumentationTemplatesUiBinding;
        }

        private void AddNewDocument()
        {
            CurrentUiBinding = NewDocumentUiBinding;
        }

        public string DictionaryModuleHeader { get; set; }
        public string ModuleIcon { get; set; }

        public ICommand AddNewDocumentCommand { get; }
        public ICommand BackCommand { get; }

        private UiBinding<IDocumentationPartViewModel> _currentUiBinding;
        public UiBinding<IDocumentationPartViewModel> CurrentUiBinding
        {
            get => _currentUiBinding;
            set => SetProperty(ref _currentUiBinding, value);
        }

        public UiBinding<IDocumentationPartViewModel> NewDocumentUiBinding { get; }
        public UiBinding<IDocumentationPartViewModel> DocumentationTemplatesUiBinding { get;}
    }
}
