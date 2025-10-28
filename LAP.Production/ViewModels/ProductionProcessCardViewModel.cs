using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Production;

namespace LAP.Production.ViewModels
{
    public class ProductionProcessCardViewModel : IProductionProcessCardViewModel
    {
        public ProductionProcessCardViewModel(ICommand backCommand, ICommand startProcessCommand)
        {
            BackCommand = backCommand;
            StartProcessCommand = startProcessCommand;
        }

        public ICommand BackCommand { get; set; }
        public ICommand StartProcessCommand { get; set; }
    }

}
