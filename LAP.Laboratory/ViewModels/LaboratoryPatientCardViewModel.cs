using System.Windows;
using System.Windows.Input;
using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Laboratory;

namespace LAP.Laboratory.ViewModels
{
    internal class LaboratoryPatientCardViewModel : ILaboratoryPartViewModel
    {
        public ICommand BackCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand ShowPatientHistoryCommand { get; }

        public LaboratoryPatientCardViewModel(ICommand backCommand, ICommand showPatientHistoryCommand)
        {
            BackCommand = backCommand;
            ShowPatientHistoryCommand = showPatientHistoryCommand;

            SaveCommand = new RelayCommand(_ => Save());
        }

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
