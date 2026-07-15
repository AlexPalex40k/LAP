using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Contracts;
using LAP.Laboratory.Views;

namespace LAP.Laboratory.ViewModels
{
    internal class LaboratoryResearchResultViewModelFactory : ILaboratoryResearchResultViewModelFactory
    {
        public WindowBinding<ILaboratoryPartViewModel> Create()
        {
            var viewModel = new LaboratoryResearchResultViewModel();
            var view = new LaboratoryResearchResultView
            {
                DataContext = viewModel
            };

            return new WindowBinding<ILaboratoryPartViewModel>(view, viewModel);
        }
    }
}
