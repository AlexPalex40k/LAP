using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Laboratory;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryAnalysisViewModel : ILaboratoryPartViewModel
    {
        public LaboratoryAnalysisViewModel(ICommand backCommand)
        {
            BackCommand = backCommand;
        }

        public ICommand BackCommand { get; }
    }
}
