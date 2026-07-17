using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace LAP.Resources
{
    public static class TestData
    {
        public const string AllPatientsFile = "AllPatients.json";
        public const string SampleDataFile = "SampleData.json";
        public const string ResearchAnalysisFile = "LaboratoryResearch.json";
        public const string DeviceDataFile = "DeviceData.json";
        public const string ResearchResultsFile = "ResearchResults.json";
        public const string ProcessDataFile = "ProcessData.json";
        public const string ReportSectionsFile = "ReportSections.json";
        public const string WarehouseProductionFile = "WarehouseProduction.json";
        public const string WarehouseProcurementFile = "WarehouseProcurement.json";

        public const string TestDirectory = "TestData";

        public static string GetFilePath(string fileName)
        {
            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                TestDirectory,
                fileName);
        }

        public static Task LoadFromFileAsync<T>(
            ObservableCollection<T> collection)
            where T : class
        {
            return LoadFromFileAsync(collection, ProcessDataFile);
        }

        public static async Task LoadFromFileAsync<T>(
            ObservableCollection<T> collection,
            string fileName)
            where T : class
        {
            ArgumentNullException.ThrowIfNull(collection);

            string filePath = GetFilePath(fileName);

            await DeserializeAsync(collection, filePath);
        }

        private static async Task DeserializeAsync<T>(
            ObservableCollection<T> collection,
            string filePath)
            where T : class
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    collection.Clear();
                    return;
                }

                string json = await File.ReadAllTextAsync(filePath);

                var options = new JsonSerializerOptions
                {
                    Converters =
                    {
                        new JsonStringEnumConverter()
                    }
                };

                var data = JsonSerializer.Deserialize<List<T>>(json, options)
                           ?? new List<T>();

                collection.Clear();

                foreach (T item in data)
                {
                    collection.Add(item);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(
                    $"{Dictionary.Deserialization_error}:\n{e.Message}",
                    Dictionary.Error,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                throw;
            }
        }
    }
}