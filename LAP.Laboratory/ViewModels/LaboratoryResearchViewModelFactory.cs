using System.Windows.Input;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Views;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryResearchViewModelFactory : ILaboratoryResearchViewModelFactory
    {
        public UiBinding<ILaboratoryPartViewModel> Create(ICommand addNewAnalysisCommand,
            ICommand addNewPatientCommand,
            ICommand showPatientCardCommand,
            ICommand showResearchResultCommand)
        {
            var viewModel = new LaboratoryResearchViewModel(
                addNewAnalysisCommand, 
                addNewPatientCommand, 
                showPatientCardCommand,
                showResearchResultCommand);

            var view = new LaboratoryResearchView
            {
                DataContext = viewModel
            };

            return new UiBinding<ILaboratoryPartViewModel>(view, viewModel);
        }
    }
}
