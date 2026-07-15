using System.Windows;
using System.Windows.Input;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Laboratory;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryPatientViewModel : ILaboratoryPartViewModel
    {
        public LaboratoryPatientViewModel(ICommand backCommand)
        {
            BackCommand = backCommand;
            SaveCommand = new RelayCommand(_ => Save());
        }

        public ICommand BackCommand { get; }
        public ICommand SaveCommand { get; }

        private void Save()
        {
            MessageBox.Show(
                messageBoxText: "Файл сохранен (нет)",
                caption: "Заглушка",
                button: MessageBoxButton.OK,
                icon: MessageBoxImage.Information,
                defaultResult: MessageBoxResult.OK);
        }
    }
}
