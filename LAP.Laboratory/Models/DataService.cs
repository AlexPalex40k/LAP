using LAP.Resources;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace LAP.Laboratory.Models
{
    public static class DataService
    {
        private static Task? _initializationTask;

        /// <summary>
        /// Коллекция доступных устройств лаборатории.
        /// </summary>
        public static ObservableCollection<Device> Devices { get; } = new();

        /// <summary>
        /// Коллекция зарегистрированных пациентов.
        /// </summary>
        public static ObservableCollection<PatientData> Patients { get; } = new();

        /// <summary>
        /// Коллекция образцов, доступных для анализа.
        /// </summary>
        public static ObservableCollection<SampleData> Samples { get; } = new();

        /// <summary>
        /// Коллекция лабораторных исследований.
        /// </summary>
        public static ObservableCollection<LaboratoryResearch> ResearchAnalyses { get; } = new();

        /// <summary>
        /// Загружает тестовые данные из JSON-файлов.
        /// </summary>
        public static Task InitializeAsync()
        {
            return _initializationTask ??= LoadDataAsync();
        }

        private static async Task LoadDataAsync()
        {
            await TestData.LoadFromFileAsync(
                Patients,
                TestData.AllPatientsFile);

            await TestData.LoadFromFileAsync(
                Samples,
                TestData.SampleDataFile);

            await TestData.LoadFromFileAsync(
                ResearchAnalyses,
                TestData.ResearchAnalysisFile);

            await TestData.LoadFromFileAsync(
                Devices,
                TestData.DeviceDataFile);
        }

        //TODO
        public static async Task SavePatientsAsync()
        {
            await SaveDataAsync(TestData.AllPatientsFile, Patients);
        }

        public static async Task SaveSamplesAsync()
        {
            await SaveDataAsync(TestData.SampleDataFile, Samples);
        }

        public static async Task SaveResearchAnalysesAsync()
        {
            await SaveDataAsync(
                TestData.ResearchAnalysisFile,
                ResearchAnalyses);
        }

        public static async Task SaveDevicesAsync()
        {
            await SaveDataAsync(TestData.DeviceDataFile, Devices);
        }

        public static async Task AddDeviceAsync(Device device)
        {
            ArgumentNullException.ThrowIfNull(device);

            Devices.Add(device);

            await SaveDevicesAsync();
        }

        private static async Task SaveDataAsync<T>(
            string fileName,
            ObservableCollection<T> data)
        {
            string filePath = TestData.GetFilePath(fileName);

            string? directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters =
                {
                    new System.Text.Json.Serialization.JsonStringEnumConverter()
                }
            };

            string json = JsonSerializer.Serialize(data, options);

            await File.WriteAllTextAsync(filePath, json);
        }
    }
}