using LAP.Contracts.Helpers;
using LAP.Contracts.Modules.LAP.Laboratory;
using LAP.Laboratory.Models;
using LAP.Resources;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace LAP.Laboratory.ViewModels
{
    internal class LaboratoryResearchResultViewModel : ILaboratoryPartViewModel
    {
        public LaboratoryResearchResultViewModel()
        {
            //Results = new ObservableCollection<AnalysisResult>()
            //{
            //    new() { Parameter = "Hemoglobin", Value = "14.5", Unit = "g/dL", ReferenceRange = "12.0 - 16.0" },
            //    new() { Parameter = "White Blood Cells", Value = "6.7", Unit = "10^3/μL", ReferenceRange = "4.0 - 11.0" },
            //    new() { Parameter = "Platelets", Value = "250", Unit = "10^3/μL", ReferenceRange = "150 - 450" }
            //};
            Results = LoadData<AnalysisResult>(TestData.ResearchResultsFile);

            PrintCommand = new RelayCommand(_ => Print());
        }

        public ICommand PrintCommand { get; }

        public ObservableCollection<AnalysisResult> Results { get; set; }

        private static ObservableCollection<T> LoadData<T>(string filePath) where T : new()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<ObservableCollection<T>>(json) ?? new ObservableCollection<T>();
            }

            return new ObservableCollection<T>();
        }


        private void Print()
        {
            //Note. Оставлено как напоминание о небходимости реализации печати.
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
