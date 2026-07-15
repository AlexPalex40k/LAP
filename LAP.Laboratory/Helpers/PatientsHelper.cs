using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using LAP.Laboratory.Models;
using LAP.Resources;

namespace LAP.Helpers
{
    internal static class PatientsHelper
    {
        internal static ObservableCollection<PatientData> LoadPatientsFromFile()
        {
            var allPatients = new ObservableCollection<PatientData>();
            if (File.Exists(TestData.AllPatientsFile))
            {
                string json = File.ReadAllText(TestData.AllPatientsFile);

                var patients = JsonSerializer.Deserialize<List<PatientData>>(json);

                foreach (var patient in patients)
                {
                    allPatients.Add(patient);
                }
            }
            return allPatients;
        }

        internal static void SavePatientsToFile(ObservableCollection<PatientData> patients)
        {
            string json = JsonSerializer.Serialize(patients);
            File.WriteAllText(TestData.AllPatientsFile, json);
        }

        internal static string GenerateMedicalCardNumber()
        {
            return "MC" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        internal static int GeneratePatientId(List<PatientData> patients)
        {
            if (patients.Count == 0)
            {
                return 1;
            }
            return patients.Max(p => p.Id) + 1;
        }
    }
}
