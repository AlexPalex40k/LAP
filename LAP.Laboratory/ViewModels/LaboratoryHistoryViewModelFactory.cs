using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Views;

namespace LAP.Laboratory.ViewModels
{
    internal class LaboratoryHistoryViewModelFactory : ILaboratoryHistoryViewModelFactory
    {
        public WindowBinding<ILaboratoryPartViewModel> Create()
        {
            var viewModel = new LaboratoryHistoryViewModel();
            var view = new LaboratoryHistoryView
            {
                DataContext = viewModel
            };

            return new WindowBinding<ILaboratoryPartViewModel>(view, viewModel);
        }
    }
}
