using LAP.Contracts.Interfaces;
using LAP.Contracts;
using LAP.Contracts.Modules.LAP.Workflow;
using LAP.Workflow.Views;

namespace LAP.Workflow.ViewModels
{
    public class WorkflowViewModelFactory: IWorkflowViewModelFactory
    {
        public UiBinding<IModuleViewModel> Create()
        {
            var viewModel = new WorkflowViewModel();
            var view = new WorkflowView
            {
                DataContext = viewModel
            };

            return new UiBinding<IModuleViewModel>(view, viewModel);
        }
    }
}
