using LAP.Resources;
using System.Collections.ObjectModel;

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
        /// Загружает тестовые данные из SQLite.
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
            await TestData.SaveAsync(Patients, TestData.AllPatientsFile);
        }

        public static async Task SaveSamplesAsync()
        {
            await TestData.SaveAsync(Samples, TestData.SampleDataFile);
        }

        public static async Task SaveResearchAnalysesAsync()
        {
            await TestData.SaveAsync(
                ResearchAnalyses,
                TestData.ResearchAnalysisFile);
        }

        public static async Task SaveDevicesAsync()
        {
            await TestData.SaveAsync(Devices, TestData.DeviceDataFile);
        }

        public static async Task AddDeviceAsync(Device device)
        {
            ArgumentNullException.ThrowIfNull(device);

            Devices.Add(device);

            await SaveDevicesAsync();
        }

    }
}
