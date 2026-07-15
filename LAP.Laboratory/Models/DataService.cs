using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using LAP.Resources;

namespace LAP.Laboratory.Models
{
    public static class DataService
    {
        private static ObservableCollection<PatientData> _patients;
        private static ObservableCollection<SampleData> _samples;
        private static ObservableCollection<LaboratoryResearch> _researchAnalyses;
        private static ObservableCollection<Device> _devices;

        /// <summary>
        /// Коллекция доступных устройств лаборатории.
        /// </summary>
        public static ObservableCollection<Device> Devices
        {
            get
            {
                if (_devices == null)
                {
                    _devices = LoadData<Device>(TestData.DeviceDataFile);
                }

                return _devices;
            }
        }

        /// <summary>
        /// Коллекция зарегистрированных пациентов.
        /// </summary>
        public static ObservableCollection<PatientData> Patients
        {
            get
            {
                if (_patients == null)
                {
                    _patients = LoadData<PatientData>(TestData.AllPatientsFile);
                }

                return _patients;
            }
        }

        /// <summary>
        /// Коллекция образцов, доступных для анализа.
        /// </summary>
        public static ObservableCollection<SampleData> Samples
        {
            get
            {
                if (_samples == null)
                {
                    _samples = LoadData<SampleData>(TestData.SampleDataFile);
                }

                return _samples;
            }
        }

        private static ObservableCollection<T> LoadData<T>(string filePath) where T : new()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<ObservableCollection<T>>(json) ?? new ObservableCollection<T>();
            }

            return new ObservableCollection<T>();
        }

        public static void SavePatients()
        {
            SaveData(TestData.AllPatientsFile, _patients);
        }

        public static void SaveSamples()
        {
            SaveData(TestData.SampleDataFile, _samples);
        }

        public static void SaveResearchAnalyses()
        {
            SaveData(TestData.ResearchAnalysisFile, _researchAnalyses);
        }

        public static void SaveDevices()
        {
            SaveData(TestData.DeviceDataFile, _devices);
        }

        public static void AddDevice(Device device)
        {
            if (device == null)
            {
                throw new ArgumentNullException(nameof(device));
            }

            Devices.Add(device);
            SaveDevices();
        }

        private static void SaveData<T>(string filePath, ObservableCollection<T> data)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}
