using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;

namespace LAP.Resources
{
    public class TestData
    {
        public static Color Green = Color.FromArgb(255, 146, 204, 168);
        public static Color Yellow = Color.FromArgb(255, 235, 220, 115);
        public static string AllPatientsFile = "AllPatients.json";
        public static string SampleDataFile = "SampleData.json";
        public static string ResearchAnalysisFile = "LaboratoryResearch.json";
        public static string DeviceDataFile = "DeviceData.json";
        public static string ResearchResultsFile = "ResearchResults.json";
        public static string ProcessData = "ProcessData.json";
        public static string ReportSectionsFile = "ReportSections.json";
        public static string WarehouseProductionFile = "WarehouseProduction.json";
        public static string WarehouseProcurementFile = "WarehouseProcurement.json";
        public static string TestDirectory = "TestData";

        public static async Task LoadFromFileAsync<T>(ObservableCollection<T> collection) where T : class
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestDirectory, ProcessData);
            await Deserialize(collection, filePath);
        }

        public static async Task LoadFromFileAsync<T>(ObservableCollection<T> collection, string fileName) where T : class
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, TestDirectory, fileName);
            await Deserialize(collection, filePath);
        }

        private static async Task Deserialize<T>(ObservableCollection<T> collection, string filePath) where T : class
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
                    $"{Dictionary.Deserialization_error}:\n {e.Message}",
                    Dictionary.Error,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                throw;
            }
        }
    }
}
