using LAP.Contracts;
using LAP.Contracts.Interfaces;
using LAP.Contracts.Modules.LAP.Reporting;
using LAP.Reporting.Views;

namespace LAP.Reporting.ViewModels
{
    public class ReportingViewModelFactory : IReportingViewModelFactory
    {
        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new ReportingViewModel();
            var view = new ReportingView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
