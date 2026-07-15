using System.Windows.Input;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Views;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryPatientViewModelFactory : ILaboratoryPatientViewModelFactory
    {
        public UiBinding<ILaboratoryPartViewModel> Create(ICommand backCommand)
        {
            var viewModel = new LaboratoryPatientViewModel(backCommand);
            var view = new LaboratoryPatientView
            {
                DataContext = viewModel
            };

            return new UiBinding<ILaboratoryPartViewModel>(view, viewModel);
        }
    }
}
