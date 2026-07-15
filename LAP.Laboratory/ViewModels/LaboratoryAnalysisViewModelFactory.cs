using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Contracts;
using LAP.Laboratory.Views;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryAnalysisViewModelFactory : ILaboratoryAnalysisViewModelFactory
    {
        public UiBinding<ILaboratoryPartViewModel> Create(ICommand backCommand)
        {
            var viewModel = new LaboratoryAnalysisViewModel(backCommand);
            var view = new LaboratoryAnalysisView
            {
                DataContext = viewModel
            };

            return new UiBinding<ILaboratoryPartViewModel>(view, viewModel);
        }
    }
}
