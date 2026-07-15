using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Contracts;
using LAP.Laboratory.Views;
using System.Windows.Input;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryPatientCardViewModelFactory : ILaboratoryPatientCardViewModelFactory
    {
        public UiBinding<ILaboratoryPartViewModel> Create(ICommand backCommand, ICommand showPatientHistoryCommand)
        {
            var viewModel = new LaboratoryPatientCardViewModel(backCommand, showPatientHistoryCommand);
            var view = new LaboratoryPatientCardView
            {
                DataContext = viewModel
            };

            return new UiBinding<ILaboratoryPartViewModel>(view, viewModel);
        }
    }
}
