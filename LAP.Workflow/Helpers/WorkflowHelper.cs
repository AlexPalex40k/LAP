using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Media;
using LAP.Contracts.Interfaces;
using LAP.Resources;
using LAP.Workflow.Models;

namespace LAP.Workflow.Helpers
{
    internal static class WorkflowHelper
    {
        internal static (ObservableCollection<IDataItem>,ObservableCollection<Device>) LoadDataFromJson(string allPatientsFilePath, string sampleDataFilePath, string researchAnalysesFile, string deviceDataFilePath)
        {
            var selectedPatients = LoadSelectedData<IDataItem>(allPatientsFilePath);
            //var selectedPatients = LoadSelectedData<PatientData>(allPatientsFilePath);
            //var selectedSampleData = LoadSelectedData<SampleData>(sampleDataFilePath);
            var selectedSampleData = LoadSelectedData<IDataItem>(sampleDataFilePath);
            var researchAnalysesData = LoadSelectedData<IDataItem>(researchAnalysesFile);
            //var researchAnalysesData = LoadSelectedData<LaboratoryResearch>(researchAnalysesFile);
            var selectedDeviceData = LoadSelectedData<Device>(deviceDataFilePath);
             
            var devices = new ObservableCollection<Device>();
            foreach (var device in selectedDeviceData)
            {
                devices.Add(device);
            }

            var combinedPatients = selectedPatients.Cast<IDataItem>()
                .Concat(selectedSampleData.Cast<IDataItem>())
                .Concat(researchAnalysesData.Cast<IDataItem>())
                .ToList();

            return (new ObservableCollection<IDataItem>(combinedPatients), devices);
        }

        private static List<T> LoadSelectedData<T>(string filePath) where T : IDataItem
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            var json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<List<T>>(json);
            return data?.Where(p => p.IsSelected).ToList() ?? new List<T>();
        }

        internal static async Task AnimateTransfer(Border element)
        {
            double duration = 1;
            int steps = 100;
            var brush = new LinearGradientBrush(TestData.Green, Colors.White, 0);
            element.Background = brush;

            for (int i = 0; i <= steps; i++)
            {
                brush.GradientStops.Clear();
                brush.GradientStops.Add(new GradientStop(TestData.Yellow, (double)i / steps));
                brush.GradientStops.Add(new GradientStop(Colors.White, (double)i / steps + 0.1));
                await Task.Delay((int)(duration * 1000 / steps));
            }
            var solidBrush = new SolidColorBrush(TestData.Green);
            element.Background = solidBrush;
        }
    }
}
