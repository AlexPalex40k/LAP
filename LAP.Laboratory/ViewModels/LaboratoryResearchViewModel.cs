using LAP.Laboratory.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows.Input;
using LAP.Contracts.Modules.LAP.Laboratory;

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
        }

        public ICommand AddNewAnalysisCommand { get; }
        public ICommand AddNewPatientCommand { get; }
        public ICommand ShowPatientCardCommand { get; }
        public ICommand ShowResearchResultCommand { get; }

        public ObservableCollection<PatientData> PatientCollection =>
            DataService.Patients;

        public ObservableCollection<LaboratoryResearch> ResearchAnalysisCollection =>
            DataService.ResearchAnalyses;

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
