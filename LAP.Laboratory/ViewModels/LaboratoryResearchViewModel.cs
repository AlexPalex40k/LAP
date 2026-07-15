using LAP.Laboratory.Models;
using LAP.Resources;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Laboratory;
using System.Text.Json.Serialization;

namespace LAP.Laboratory.ViewModels
{
    public class LaboratoryResearchViewModel : ILaboratoryPartViewModel
    {
        public LaboratoryResearchViewModel(ICommand addNewAnalysisCommand,
            ICommand addNewPatientCommand,
            ICommand showPatientCardCommand, 
            ICommand showResearchResultCommand)
        {
            AddNewAnalysisCommand = addNewAnalysisCommand;
            AddNewPatientCommand = addNewPatientCommand;
            ShowPatientCardCommand = showPatientCardCommand;
            ShowResearchResultCommand = showResearchResultCommand;

            LoadResearchAnalysesAsync().ConfigureAwait(ConfigureAwaitOptions.None).GetAwaiter();
        }

        public ICommand AddNewAnalysisCommand { get; }
        public ICommand AddNewPatientCommand { get; }
        public ICommand ShowPatientCardCommand { get; }
        public ICommand ShowResearchResultCommand { get; }

        public ObservableCollection<PatientData> PatientCollection { get; set; } = new();
        public ObservableCollection<LaboratoryResearch> ResearchAnalysisCollection { get; set; } = new();

        private async Task LoadResearchAnalysesAsync()
        {
            string researchAnalysisPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestData.TestDirectory, TestData.ResearchAnalysisFile);
            if (File.Exists(researchAnalysisPath))
            {
                await LoadFromFileAsync(researchAnalysisPath, ResearchAnalysisCollection);
            }

            string allPatientsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestData.TestDirectory, TestData.AllPatientsFile);
            if (File.Exists(allPatientsPath))
            {
                await LoadFromFileAsync(allPatientsPath, PatientCollection);
            }
        }

        private async Task LoadFromFileAsync<T>(string filePath, ObservableCollection<T> collection) where T : class
        {
            string json = await File.ReadAllTextAsync(filePath);
            try
            {
                var options = new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() }
                };
                var data = JsonSerializer.Deserialize<List<T>>(json, options);

                collection.Clear();

                foreach (var item in data)
                {
                    collection.Add(item);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке данных Json:\n {e.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                throw;
            }

        }

        /// <summary>
        /// Сохраняет данные в формате json.
        /// Note. Оставлено как напоминание о желательной реализации.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="collection"></param>
        /// <returns></returns>
        private async Task SaveToFileAsync<T>(string filePath, ObservableCollection<T> collection) where T : class
        {
            string json = JsonSerializer.Serialize(collection);
            await File.WriteAllTextAsync(filePath, json);
        }


        /// <summary>
        /// Поиск результатов анализов.
        /// Note. Оставлено как напоминание о желательной реализации.
        /// </summary>
        private void SearchResearchAnalyses()
        {
            //ViewHelper.SearchData(SearchResearchAnalysisTextBox.Text, ResearchAnalysisCollection, DataGridResearch, item =>
            //    item.SampleNumber.ToLower().Contains(SearchResearchAnalysisTextBox.Text.ToLower()) ||
            //    item.Biomaterial.ToLower().Contains(SearchResearchAnalysisTextBox.Text.ToLower())
            //);
        }

        /// <summary>
        /// Поиск результатов анализов.
        /// Note. Оставлено как напоминание о желательной реализации.
        /// </summary>
        private void SearchPatient()
        {
            //string searchText = SearchTextBox.Text.ToLower();

            //ViewHelper.SearchData(searchText, PatientCollection, PatientsDataGrid, patient =>
            //        (patient.PatientName != null && patient.PatientName.ToLower().Contains(searchText)) ||
            //        (patient.MedicalCard != null && patient.MedicalCard.ToLower().Contains(searchText)) ||
            //        (patient.City != null && patient.City.ToLower().Contains(searchText)) ||
            //        (patient.Phone != null && patient.Phone.ToLower().Contains(searchText)));
        }
    }
}
