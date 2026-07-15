using LAP.Contracts.Modules.LAP.Laboratory;
using System.Windows.Input;
using System.Windows;
using LAP.Contracts.Helpers;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryHistoryViewModel : ILaboratoryPartViewModel
    {
        public LaboratoryHistoryViewModel()
        {
            PrintCommand = new RelayCommand(_ => Print());
        }
        public ICommand PrintCommand { get; }

        /// <summary>
        /// Печатать документ.
        /// Note. Оставлено как напоминание о желательной реализации.
        /// </summary>
        private void Print()
        {
            //Note. Оставлено как напоминание о предыдущей реализации.
            //PrintHelper.PrintDataGrid(ResultsDataGrid, "Analyses Results");

            MessageBox.Show(
                messageBoxText: "Файл отправлен на печать (нет)",
                caption: "Заглушка",
                button: MessageBoxButton.OK,
                icon: MessageBoxImage.Information,
                defaultResult: MessageBoxResult.OK);

            var window = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.DataContext == this);

            if (window != null)
            {
                window.Close();
            }
        }
    }
}
