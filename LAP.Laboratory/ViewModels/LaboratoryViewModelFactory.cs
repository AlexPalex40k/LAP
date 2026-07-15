using LAP.Contracts.Interfaces;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Views;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryViewModelFactory : ILaboratoryViewModelFactory
    {
        private readonly ILaboratoryHistoryViewModelFactory _laboratoryHistoryViewModelFactory;
        private readonly ILaboratoryPatientViewModelFactory _laboratoryPatientViewModelFactory;
        private readonly ILaboratoryResearchViewModelFactory _laboratoryResearchViewModelFactory;
        private readonly ILaboratoryAnalysisViewModelFactory _laboratoryAnalysisViewModelFactory;
        private readonly ILaboratoryPatientCardViewModelFactory _laboratoryPatientCardViewModelFactory;
        private readonly ILaboratoryResearchResultViewModelFactory _laboratoryResultsViewModelFactory;

        public LaboratoryViewModelFactory(ILaboratoryHistoryViewModelFactory laboratoryHistoryViewModelFactory,
            ILaboratoryPatientViewModelFactory laboratoryPatientViewModelFactory, 
            ILaboratoryResearchViewModelFactory laboratoryResearchViewModelFactory, 
            ILaboratoryAnalysisViewModelFactory laboratoryAnalysisViewModelFactory,
            ILaboratoryPatientCardViewModelFactory laboratoryPatientCardViewModelFactory, 
            ILaboratoryResearchResultViewModelFactory laboratoryResultsViewModelFactory)
        {
            _laboratoryHistoryViewModelFactory = laboratoryHistoryViewModelFactory;
            _laboratoryPatientViewModelFactory = laboratoryPatientViewModelFactory;
            _laboratoryResearchViewModelFactory = laboratoryResearchViewModelFactory;
            _laboratoryAnalysisViewModelFactory = laboratoryAnalysisViewModelFactory;
            _laboratoryPatientCardViewModelFactory = laboratoryPatientCardViewModelFactory;
            _laboratoryResultsViewModelFactory = laboratoryResultsViewModelFactory;
        }

        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new LaboratoryViewModel(
                _laboratoryHistoryViewModelFactory, 
                _laboratoryPatientViewModelFactory, 
                _laboratoryResearchViewModelFactory,
                _laboratoryAnalysisViewModelFactory, 
                _laboratoryPatientCardViewModelFactory,
                _laboratoryResultsViewModelFactory);

            var view = new LaboratoryView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
